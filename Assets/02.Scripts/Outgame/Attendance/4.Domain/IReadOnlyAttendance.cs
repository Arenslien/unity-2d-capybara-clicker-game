using System;

// 출석 상태(사이클 시작일, 받은 칸 수, 마지막 수령일)를 읽기만 하는 약속. 상태는 AttendanceManager.TryClaim으로만 바꾼다.
public interface IReadOnlyAttendance
{
    DateTime CycleStartDate { get; }

    int ClaimedCount { get; }

    // 아직 받지 않았으면 null이다
    DateTime? LastClaimDate { get; }

    bool IsCycleOver(DateTime today);

    bool HasClaimedOn(DateTime today);

    bool CanClaim(DateTime today);
}
