using System;
using NUnit.Framework;

// 7일 기간제 출석 사이클 규칙과 KST 날짜 계산을 확인하는 테스트.
public class AttendanceTests
{
    private static readonly DateTime Day1 = new DateTime(2026, 12, 1);

    private static DateTime Day(int number) => Day1.AddDays(number - 1);

    [Test]
    public void IReadOnlyAttendance로_읽으면_받은_상태를_그대로_보여_준다()
    {
        // 준비: 1일에 시작해 1일에 받은 Attendance를 읽기 전용 인터페이스로 본다.
        Attendance attendance = Attendance.StartCycle(Day(1));
        attendance.TryClaim(Day(1));
        IReadOnlyAttendance readOnly = attendance;

        // 실행·확인: 세 값과 세 판정이 모두 맞다.
        Assert.That(readOnly.CycleStartDate, Is.EqualTo(Day(1)));
        Assert.That(readOnly.ClaimedCount, Is.EqualTo(1));
        Assert.That(readOnly.LastClaimDate, Is.EqualTo(Day(1)));
        Assert.That(readOnly.CanClaim(Day(1)), Is.False);
        Assert.That(readOnly.HasClaimedOn(Day(1)), Is.True);
        Assert.That(readOnly.IsCycleOver(Day(8)), Is.True);
    }

    [Test]
    public void 새_사이클은_첫날부터_받을_수_있다()
    {
        // 준비: 1일에 시작한 사이클을 만든다.
        Attendance attendance = Attendance.StartCycle(Day(1));

        // 실행·확인: 1일에 받을 수 있다.
        Assert.That(attendance.CanClaim(Day(1)), Is.True);
    }

    [Test]
    public void 하루에_한_번만_받을_수_있다()
    {
        // 준비: 1일에 시작한 사이클에서 한 번 받는다.
        Attendance attendance = Attendance.StartCycle(Day(1));
        attendance.TryClaim(Day(1));

        // 실행: 같은 날 다시 받는다.
        bool result = attendance.TryClaim(Day(1));

        // 확인: 받지 못하고 칸 수는 1이다.
        Assert.That(result, Is.False);
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
    }

    [Test]
    public void 빠진_날이_있어도_사이클_안이면_다음_칸을_받는다()
    {
        // 준비: 1일에 시작한 사이클을 만든다.
        Attendance attendance = Attendance.StartCycle(Day(1));

        // 실행: 1, 3, 6일에 받는다.
        attendance.TryClaim(Day(1));
        attendance.TryClaim(Day(3));
        attendance.TryClaim(Day(6));

        // 확인: 3칸을 받았고 마지막 수령일은 6일이다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(3));
        Assert.That(attendance.LastClaimDate, Is.EqualTo(Day(6)));
    }

    [Test]
    public void 시작일부터_7일째까지는_같은_사이클이다()
    {
        // 준비: 1일에 시작한 사이클을 만든다.
        Attendance attendance = Attendance.StartCycle(Day(1));

        // 실행·확인: 7일에는 끝나지 않았고 8일에는 끝났다.
        Assert.That(attendance.IsCycleOver(Day(7)), Is.False);
        Assert.That(attendance.IsCycleOver(Day(8)), Is.True);
    }

    [Test]
    public void 사이클이_끝나면_받을_수_없다()
    {
        // 준비: 1일에 시작해 1일에 한 번 받는다.
        Attendance attendance = Attendance.StartCycle(Day(1));
        attendance.TryClaim(Day(1));

        // 실행: 사이클을 새로 시작하지 않고 8일에 받는다.
        bool result = attendance.TryClaim(Day(8));

        // 확인: 받지 못한다.
        Assert.That(result, Is.False);
    }

    [Test]
    public void 일_삼_육_십일에_접속하면_십일에_새_사이클_첫_칸을_받는다()
    {
        // 준비: 1일에 시작해 1, 3, 6일에 받는다.
        Attendance attendance = Attendance.StartCycle(Day(1));
        attendance.TryClaim(Day(1));
        attendance.TryClaim(Day(3));
        attendance.TryClaim(Day(6));

        // 실행: 10일에 접속해 새 사이클을 시작하고 받는다.
        bool started = attendance.TryStartNewCycle(Day(10));
        bool claimed = attendance.TryClaim(Day(10));

        // 확인: 10일 시작 사이클의 첫 칸을 받았다.
        Assert.That(started, Is.True);
        Assert.That(claimed, Is.True);
        Assert.That(attendance.CycleStartDate, Is.EqualTo(Day(10)));
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
    }

    [Test]
    public void 사이클이_이어지는_중에는_새로_시작하지_않는다()
    {
        // 준비: 1일에 시작해 1일에 받는다.
        Attendance attendance = Attendance.StartCycle(Day(1));
        attendance.TryClaim(Day(1));

        // 실행: 7일에 새 사이클을 시작해 본다.
        bool started = attendance.TryStartNewCycle(Day(7));

        // 확인: 시작하지 않고 상태도 그대로다.
        Assert.That(started, Is.False);
        Assert.That(attendance.CycleStartDate, Is.EqualTo(Day(1)));
        Assert.That(attendance.ClaimedCount, Is.EqualTo(1));
    }

    [Test]
    public void 접속만_하고_받지_않아도_접속일에_새_사이클이_시작된다()
    {
        // 준비: 1일에 시작한 사이클을 만든다.
        Attendance attendance = Attendance.StartCycle(Day(1));

        // 실행: 10일에 접속만 하고, 12일에 받는다.
        attendance.TryStartNewCycle(Day(10));
        attendance.TryClaim(Day(12));

        // 확인: 사이클 시작일은 접속한 10일이고 16일까지 이어진다.
        Assert.That(attendance.CycleStartDate, Is.EqualTo(Day(10)));
        Assert.That(attendance.IsCycleOver(Day(16)), Is.False);
        Assert.That(attendance.IsCycleOver(Day(17)), Is.True);
    }

    [Test]
    public void 칠일_연속_받으면_칠칸을_모두_받고_팔일째에_초기화된다()
    {
        // 준비: 1일에 시작한 사이클을 만든다.
        Attendance attendance = Attendance.StartCycle(Day(1));

        // 실행: 1일부터 7일까지 매일 받는다.
        for (int number = 1; number <= 7; number++)
        {
            attendance.TryClaim(Day(number));
        }

        // 확인: 7칸을 받았고, 8일에 새 사이클이 시작된다.
        Assert.That(attendance.ClaimedCount, Is.EqualTo(Attendance.CycleDays));
        Assert.That(attendance.TryStartNewCycle(Day(8)), Is.True);
        Assert.That(attendance.ClaimedCount, Is.EqualTo(0));
    }

    [Test]
    public void 받은_칸_수가_범위를_벗어나면_만들_수_없다()
    {
        // 실행·확인: 8칸이나 -1칸으로는 만들 수 없다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Attendance(Day(1), 8, Day(7)));
        Assert.Throws<ArgumentOutOfRangeException>(() => new Attendance(Day(1), -1, null));
    }

    [Test]
    public void 받은_칸_수와_마지막_수령일이_맞지_않으면_만들_수_없다()
    {
        // 실행·확인: 받은 칸이 있는데 수령일이 없거나, 받은 칸이 없는데 수령일이 있으면 막는다.
        Assert.Throws<ArgumentException>(() => new Attendance(Day(1), 2, null));
        Assert.Throws<ArgumentException>(() => new Attendance(Day(1), 0, Day(1)));
    }

    [Test]
    public void KST_날짜는_UTC_15시에_바뀐다()
    {
        // 준비: UTC 14:59와 15:00을 만든다.
        DateTime beforeMidnight = new DateTime(2026, 12, 1, 14, 59, 0, DateTimeKind.Utc);
        DateTime atMidnight = new DateTime(2026, 12, 1, 15, 0, 0, DateTimeKind.Utc);

        // 실행·확인: 14:59는 KST 12월 1일, 15:00은 KST 12월 2일이다.
        Assert.That(KstCalendar.ToDate(beforeMidnight), Is.EqualTo(new DateTime(2026, 12, 1)));
        Assert.That(KstCalendar.ToDate(atMidnight), Is.EqualTo(new DateTime(2026, 12, 2)));
    }

    [Test]
    public void 다음_KST_자정까지_남은_시간을_계산한다()
    {
        // 준비: KST 23:30에 해당하는 UTC 14:30을 만든다.
        DateTime utcNow = new DateTime(2026, 12, 1, 14, 30, 0, DateTimeKind.Utc);

        // 실행·확인: 다음 KST 자정까지 30분 남았다.
        Assert.That(KstCalendar.UntilNextMidnight(utcNow), Is.EqualTo(TimeSpan.FromMinutes(30)));
    }
}
