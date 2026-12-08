using System;

// 7일 기간제 출석 사이클의 시작일, 받은 칸 수, 마지막 수령일을 들고 출석 규칙을 계산하는 엔티티.
// 날짜는 모두 KST 날짜(시각 없이 날짜만)로 다룬다.
public class Attendance : IReadOnlyAttendance
{
    public const int CycleDays = 7;

    public DateTime CycleStartDate { get; private set; }

    public int ClaimedCount { get; private set; }

    // 이번 사이클에서 아직 받지 않았으면 null이다
    public DateTime? LastClaimDate { get; private set; }

    public Attendance(DateTime cycleStartDate, int claimedCount, DateTime? lastClaimDate)
    {
        // 받은 칸 수는 0부터 7까지만 허용한다
        if (claimedCount < 0 || claimedCount > CycleDays)
        {
            throw new ArgumentOutOfRangeException(nameof(claimedCount), claimedCount, $"받은 칸 수는 0부터 {CycleDays}까지여야 합니다.");
        }

        // 받은 칸이 있으면 마지막 수령일도 있어야 하고, 없으면 마지막 수령일도 없어야 한다
        if ((claimedCount > 0) != lastClaimDate.HasValue)
        {
            throw new ArgumentException("받은 칸 수와 마지막 수령일이 맞지 않습니다.", nameof(lastClaimDate));
        }

        // 시각을 버리고 날짜만 들고 있는다
        CycleStartDate = cycleStartDate.Date;
        ClaimedCount = claimedCount;
        LastClaimDate = lastClaimDate?.Date;
    }

    public static Attendance StartCycle(DateTime today)
    {
        // 오늘 시작하고 아직 아무것도 받지 않은 사이클을 만든다
        return new Attendance(today, 0, null);
    }

    public bool IsCycleOver(DateTime today)
    {
        // 시작일로부터 7일이 지났으면 끝난 사이클이다
        return today.Date >= CycleStartDate.AddDays(CycleDays);
    }

    public bool HasClaimedOn(DateTime today)
    {
        // 마지막 수령일이 오늘이면 오늘은 이미 받았다
        return LastClaimDate == today.Date;
    }

    public bool CanClaim(DateTime today)
    {
        // 사이클이 끝나지 않았고, 오늘 받지 않았고, 남은 칸이 있어야 받을 수 있다
        return !IsCycleOver(today) && !HasClaimedOn(today) && ClaimedCount < CycleDays;
    }

    public bool TryStartNewCycle(DateTime today)
    {
        // 사이클이 아직 이어지면 그대로 둔다
        if (!IsCycleOver(today)) return false;

        // 오늘을 시작일로 하는 새 사이클로 되돌린다
        CycleStartDate = today.Date;
        ClaimedCount = 0;
        LastClaimDate = null;
        return true;
    }

    public bool TryClaim(DateTime today)
    {
        // 받을 수 없으면 바꾸지 않는다
        if (!CanClaim(today)) return false;

        // 다음 칸을 받은 것으로 기록한다
        ClaimedCount++;
        LastClaimDate = today.Date;
        return true;
    }
}
