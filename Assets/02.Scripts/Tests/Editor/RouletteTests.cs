using System;
using NUnit.Framework;

// Roulette 엔티티의 오늘 남은 횟수, 돌리기 가능 여부, 횟수 사용 규칙을 확인하는 테스트.
public class RouletteTests
{
    private static readonly DateTime Today = new DateTime(2026, 12, 9);

    [Test]
    public void 기록이_없으면_오늘_남은_횟수는_3이고_돌릴_수_있다()
    {
        // 준비: 한 번도 돌리지 않은 기록이다.
        Roulette roulette = Roulette.CreateEmpty(3);

        // 확인: 오늘 3번 남았고 돌릴 수 있다.
        Assert.That(roulette.GetRemaining(Today), Is.EqualTo(3));
        Assert.That(roulette.CanSpin(Today), Is.True);
    }

    [Test]
    public void 세_번_쓰면_0이_되고_네_번째는_거짓이며_값이_바뀌지_않는다()
    {
        // 준비: 한 번도 돌리지 않은 기록이다.
        Roulette roulette = Roulette.CreateEmpty(3);

        // 실행: 세 번 쓴다.
        Assert.That(roulette.TryUseSpin(Today), Is.True);
        Assert.That(roulette.TryUseSpin(Today), Is.True);
        Assert.That(roulette.TryUseSpin(Today), Is.True);

        // 확인: 0이 되고 돌릴 수 없다.
        Assert.That(roulette.GetRemaining(Today), Is.EqualTo(0));
        Assert.That(roulette.CanSpin(Today), Is.False);

        // 실행·확인: 네 번째는 거짓이고 값이 그대로다.
        Assert.That(roulette.TryUseSpin(Today), Is.False);
        Assert.That(roulette.RemainingSpins, Is.EqualTo(0));
        Assert.That(roulette.LastSpinDate, Is.EqualTo(Today));
    }

    [Test]
    public void 한_번_쓰면_남은_횟수가_줄고_마지막으로_돌린_날짜가_오늘이_된다()
    {
        // 준비: 한 번도 돌리지 않은 기록이다.
        Roulette roulette = Roulette.CreateEmpty(3);

        // 실행: 오늘 오후에 한 번 쓴다.
        roulette.TryUseSpin(Today.AddHours(15));

        // 확인: 2번 남았고 날짜만 남는다.
        Assert.That(roulette.RemainingSpins, Is.EqualTo(2));
        Assert.That(roulette.LastSpinDate, Is.EqualTo(Today));
    }

    [Test]
    public void 오늘_기록이면_저장된_남은_횟수를_돌려준다()
    {
        // 준비: 오늘 2번 돌려 1번 남은 기록이다.
        var roulette = new Roulette(3, 1, Today);

        // 확인: 오늘 1번 남았다.
        Assert.That(roulette.GetRemaining(Today), Is.EqualTo(1));
    }

    [Test]
    public void 어제_다_쓴_기록이면_오늘은_3번이고_돌릴_수_있다()
    {
        // 준비: 어제 0번 남은 기록이다.
        var roulette = new Roulette(3, 0, Today.AddDays(-1));

        // 확인: 오늘 3번 남았고 돌릴 수 있다.
        Assert.That(roulette.GetRemaining(Today), Is.EqualTo(3));
        Assert.That(roulette.CanSpin(Today), Is.True);
    }

    [Test]
    public void 어제_한_번만_돌린_기록이면_남은_2번은_넘어오지_않고_오늘은_3번이다()
    {
        // 준비: 어제 2번 남은 기록이다.
        var roulette = new Roulette(3, 2, Today.AddDays(-1));

        // 확인: 오늘 3번이다.
        Assert.That(roulette.GetRemaining(Today), Is.EqualTo(3));
    }

    [Test]
    public void 마지막으로_돌린_날짜가_미래여도_오류_없이_오늘은_3번이다()
    {
        // 준비: 내일(시계를 되돌린 상황) 0번 남은 기록이다.
        var roulette = new Roulette(3, 0, Today.AddDays(1));

        // 확인: 오늘 3번이고 돌릴 수 있다.
        Assert.That(roulette.GetRemaining(Today), Is.EqualTo(3));
        Assert.That(roulette.CanSpin(Today), Is.True);
    }

    [Test]
    public void 다른_날_기록에서_오늘_한_번_쓰면_3에서_1을_뺀_2번이_남는다()
    {
        // 준비: 어제 0번 남은 기록이다.
        var roulette = new Roulette(3, 0, Today.AddDays(-1));

        // 실행: 오늘 한 번 쓴다.
        bool used = roulette.TryUseSpin(Today);

        // 확인: 2번 남고 날짜가 오늘이 된다.
        Assert.That(used, Is.True);
        Assert.That(roulette.RemainingSpins, Is.EqualTo(2));
        Assert.That(roulette.LastSpinDate, Is.EqualTo(Today));
    }

    [TestCase(-1)]
    [TestCase(4)]
    public void 남은_횟수가_0부터_하루_횟수_범위_밖이면_만들_수_없다(int remaining)
    {
        // 실행·확인: 범위 밖이면 예외다.
        Assert.Throws<ArgumentOutOfRangeException>(() => new Roulette(3, remaining, Today));
    }

    [Test]
    public void 하루_횟수가_0이면_만들_수_없다()
    {
        // 실행·확인: 하루 횟수는 1 이상이어야 한다.
        Assert.Throws<ArgumentOutOfRangeException>(() => Roulette.CreateEmpty(0));
    }
}
