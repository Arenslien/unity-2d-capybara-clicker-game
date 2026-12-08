using System;
using System.Globalization;
using UnityEngine;

// 계정 이메일별로 출석 사이클 시작일·받은 칸 수·마지막 수령일을 PlayerPrefs에 저장하고 불러오는 저장소
public class PlayerPrefsAttendanceRepository : IAttendanceRepository
{
    private const string KeyPrefix = "Attendance_";
    private const string CycleStartDateKey = "CycleStartDate";
    private const string ClaimedCountKey = "ClaimedCount";
    private const string LastClaimDateKey = "LastClaimDate";
    private const string DateFormat = "yyyy-MM-dd";

    // 모든 키 앞에 붙는 계정 구분자. 예: {이메일}_Attendance_ClaimedCount
    private readonly string _accountPrefix;

    public PlayerPrefsAttendanceRepository(string email)
    {
        // 이메일이 없으면 계정을 구분할 수 없다
        if (string.IsNullOrEmpty(email))
        {
            throw new ArgumentException("저장소에는 로그인한 이메일이 필요합니다.", nameof(email));
        }

        // 이메일 뒤에 구분 문자를 붙여 키 앞부분으로 쓴다
        _accountPrefix = email + "_";
    }

    public void Save(Attendance attendance)
    {
        // 날짜는 문화권과 상관없는 yyyy-MM-dd 글자로, 받은 칸 수는 정수로 저장한다
        PlayerPrefs.SetString(GetKey(CycleStartDateKey), FormatDate(attendance.CycleStartDate));
        PlayerPrefs.SetInt(GetKey(ClaimedCountKey), attendance.ClaimedCount);

        // 아직 받지 않았으면 마지막 수령일을 빈 글자로 둔다
        string lastClaimDate = attendance.LastClaimDate.HasValue ? FormatDate(attendance.LastClaimDate.Value) : string.Empty;
        PlayerPrefs.SetString(GetKey(LastClaimDateKey), lastClaimDate);
        PlayerPrefs.Save();
    }

    public Attendance Load(DateTime today)
    {
        // 사이클 시작일이 없거나 읽을 수 없으면 오늘 시작하는 새 사이클로 본다
        if (!TryParseDate(PlayerPrefs.GetString(GetKey(CycleStartDateKey), string.Empty), out DateTime cycleStartDate))
        {
            return Attendance.StartCycle(today);
        }

        // 받은 칸 수와 마지막 수령일을 읽는다
        int claimedCount = PlayerPrefs.GetInt(GetKey(ClaimedCountKey), 0);
        DateTime? lastClaimDate = null;
        if (TryParseDate(PlayerPrefs.GetString(GetKey(LastClaimDateKey), string.Empty), out DateTime parsed))
        {
            lastClaimDate = parsed;
        }

        // 값끼리 맞지 않아 엔티티를 만들 수 없으면 오늘 시작하는 새 사이클로 본다
        try
        {
            return new Attendance(cycleStartDate, claimedCount, lastClaimDate);
        }
        catch (ArgumentException)
        {
            Debug.LogWarning($"{nameof(PlayerPrefsAttendanceRepository)}: 저장된 출석 값이 잘못되어 새 사이클로 시작합니다.");
            return Attendance.StartCycle(today);
        }
    }

    // 계정과 항목 이름으로 저장 키를 만든다
    private string GetKey(string name) => _accountPrefix + KeyPrefix + name;

    private static string FormatDate(DateTime date) => date.ToString(DateFormat, CultureInfo.InvariantCulture);

    private static bool TryParseDate(string text, out DateTime date) =>
        DateTime.TryParseExact(text, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out date);
}
