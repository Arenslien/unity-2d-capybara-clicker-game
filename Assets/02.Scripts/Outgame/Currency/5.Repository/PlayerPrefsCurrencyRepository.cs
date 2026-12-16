using System;
using System.Globalization;
using UnityEngine;

// 계정 이메일별로 재화 잔액을 PlayerPrefs에 저장하고 불러오는 저장소
public class PlayerPrefsCurrencyRepository : ICurrencyRepository
{
    private const string KeyPrefix = "Currency_";

    // 모든 키 앞에 붙는 계정 구분자. 예: {이메일}_Currency_Gold
    private readonly string _accountPrefix;

    public PlayerPrefsCurrencyRepository(string email)
    {
        // 이메일이 없으면 계정을 구분할 수 없다
        if (string.IsNullOrEmpty(email))
        {
            throw new ArgumentException("저장소에는 로그인한 이메일이 필요합니다.", nameof(email));
        }

        // 이메일 뒤에 구분 문자를 붙여 키 앞부분으로 쓴다
        _accountPrefix = email + "_";
    }

    public void Save(Currency balance)
    {
        // PlayerPrefs는 double을 지원하지 않으므로 정밀도를 잃지 않게 문자열로 저장한다
        PlayerPrefs.SetString(GetKey(balance.Type), balance.Amount.ToString("R", CultureInfo.InvariantCulture));
        PlayerPrefs.Save();
    }

    public Currency Load(CurrencyType type)
    {
        Debug.Log("재화 데이터 로드 중...");
        // 저장된 값이 재화로 쓸 수 있는 숫자이면 그 값을 돌려준다
        string saved = PlayerPrefs.GetString(GetKey(type), string.Empty);
        if (double.TryParse(saved, NumberStyles.Float, CultureInfo.InvariantCulture, out double amount)
            && amount >= 0 && !double.IsInfinity(amount))
        {
            return new Currency(type, amount);
        }

        // 저장된 값이 없거나 잘못되었으면 0을 돌려준다
        return new Currency(type, 0);
    }

    // 계정과 재화 종류로 저장 키를 만든다
    private string GetKey(CurrencyType type) => _accountPrefix + KeyPrefix + type;
}