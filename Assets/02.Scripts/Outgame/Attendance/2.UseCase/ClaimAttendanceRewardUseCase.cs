using System;

// 오늘 출석 보상 수령 한 번을 CanExecute → AttendanceManager.TryClaim → CurrencyManager.Add 순서로 묶는 유스케이스.
public class ClaimAttendanceRewardUseCase
{
    private readonly AttendanceManager _attendance;
    private readonly Action<Currency> _addCurrency;

    public ClaimAttendanceRewardUseCase(AttendanceManager attendance, Action<Currency> addCurrency)
    {
        // 출석 매니저와 재화 더하기가 없으면 만들 수 없다
        _attendance = attendance ?? throw new ArgumentNullException(nameof(attendance));
        _addCurrency = addCurrency ?? throw new ArgumentNullException(nameof(addCurrency));
    }

    public ClaimAttendanceRewardUseCase()
        : this(AttendanceManager.Instance, amount => CurrencyManager.Instance.Add(amount))
    {
    }

    public bool CanExecute()
    {
        // 오늘 받을 수 있는지 매니저에게 묻는다
        return _attendance.CanClaimToday;
    }

    public bool Execute()
    {
        // 받을 수 없으면 아무것도 하지 않는다
        if (!CanExecute()) return false;

        // 출석을 먼저 기록하고, 실패하면 재화를 더하지 않는다
        if (!_attendance.TryClaim()) return false;

        // 방금 받은 칸의 보상을 재화에 더한다
        _addCurrency(_attendance.GetReward(_attendance.Get().ClaimedCount));
        return true;
    }
}
