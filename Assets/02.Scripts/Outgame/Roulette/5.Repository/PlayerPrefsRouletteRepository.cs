using System;
using System.Globalization;
using UnityEngine;

// 계정 이메일별로 룰렛 남은 횟수와 마지막으로 돌린 날짜를 PlayerPrefs에 저장하고 불러오는 저장소
public class PlayerPrefsRouletteRepository : IRouletteRepository
{
    private const string KeyPrefix = "Roulette_";
    private const string RemainingSpinsKey = "RemainingSpins";
    private const string LastSpinDateKey = "LastSpinDate";
    private const string DateFormat = "yyyy-MM-dd";

    // 모든 키 앞에 붙는 계정 구분자. 예: {이메일}_Roulette_RemainingSpins
    private readonly string _accountPrefix;

    public PlayerPrefsRouletteRepository(string email)
    {
        // 이메일이 없으면 계정을 구분할 수 없다
        if (string.IsNullOrEmpty(email))
        {
            throw new ArgumentException("저장소에는 로그인한 이메일이 필요합니다.", nameof(email));
        }

        // 이메일 뒤에 구분 문자를 붙여 키 앞부분으로 쓴다
        _accountPrefix = email + "_";
    }

    public void Save(Roulette roulette)
    {
        // 남은 횟수는 정수로, 날짜는 문화권과 상관없는 yyyy-MM-dd 글자로 저장한다(아직 돌리지 않았으면 빈 글자)
        PlayerPrefs.SetInt(GetKey(RemainingSpinsKey), roulette.RemainingSpins);
        string lastSpinDate = roulette.LastSpinDate.HasValue
            ? roulette.LastSpinDate.Value.ToString(DateFormat, CultureInfo.InvariantCulture)
            : string.Empty;
        PlayerPrefs.SetString(GetKey(LastSpinDateKey), lastSpinDate);
        PlayerPrefs.Save();
    }

    public Roulette Load(int dailySpins)
    {
        // 남은 횟수가 없거나 0~하루 횟수 범위 밖이면 기록 없음으로 본다
        string remainingKey = GetKey(RemainingSpinsKey);
        if (!PlayerPrefs.HasKey(remainingKey)) return Roulette.CreateEmpty(dailySpins);
        int remainingSpins = PlayerPrefs.GetInt(remainingKey, dailySpins);
        if (remainingSpins < 0 || remainingSpins > dailySpins) return Roulette.CreateEmpty(dailySpins);

        // 날짜를 읽을 수 없으면 기록 없음으로 본다
        string savedDate = PlayerPrefs.GetString(GetKey(LastSpinDateKey), string.Empty);
        if (!DateTime.TryParseExact(savedDate, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime lastSpinDate))
        {
            return Roulette.CreateEmpty(dailySpins);
        }

        // 읽은 두 값으로 기록을 만든다
        return new Roulette(dailySpins, remainingSpins, lastSpinDate);
    }

    // 계정과 항목 이름으로 저장 키를 만든다
    private string GetKey(string name) => _accountPrefix + KeyPrefix + name;
}
