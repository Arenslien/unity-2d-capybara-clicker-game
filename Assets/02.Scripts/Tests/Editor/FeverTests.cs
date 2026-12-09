using System;
using NUnit.Framework;

// Fever 엔티티의 생성자 검사, 게이지 충전(TryCharge), 게이지 비율과 퍼센트, 피버 시작과 배율, 남은 시간을 확인하는 테스트.
public class FeverTests
{
    private const float RatioTolerance = 0.0001f;

    // 기획 값(100 / 15 / 2)으로 만든 Fever를 clicks번 채워 돌려준다
    private static Fever CreateCharged(int clicks)
    {
        var fever = new Fever(new FeverSpec(100, 15f, 2));
        for (int i = 0; i < clicks; i++)
        {
            fever.TryCharge();
        }
        return fever;
    }

    // 주어진 기획 값으로 만든 Fever를 clicks번 채워 돌려준다
    private static Fever CreateCharged(FeverSpec spec, int clicks)
    {
        var fever = new Fever(spec);
        for (int i = 0; i < clicks; i++)
        {
            fever.TryCharge();
        }
        return fever;
    }

    // ---- 정상 ----

    [Test]
    public void 기획_값100_15_2으로_만들면_ChargedClicks_0_RequiredClicks_100_GaugeRatio_0_GaugePercent_0_IsActive_false_DamageMultiplier_1이다()
    {
        // 준비: 기획 값(100 / 15 / 2)이다.
        var spec = new FeverSpec(100, 15f, 2);

        // 실행: Fever를 만든다.
        var fever = new Fever(spec);

        // 확인: 클릭 0, 필요 100, 게이지 0, 꺼짐, 배율 1이다.
        Assert.That(fever.ChargedClicks, Is.EqualTo(0));
        Assert.That(fever.RequiredClicks, Is.EqualTo(100));
        Assert.That(fever.GaugeRatio, Is.EqualTo(0f));
        Assert.That(fever.GaugePercent, Is.EqualTo(0));
        Assert.That(fever.IsActive, Is.False);
        Assert.That(fever.DamageMultiplier, Is.EqualTo(1d));
    }

    [Test]
    public void 새_Fever에서_한_번_부르면_true를_돌려주고_ChargedClicks_1_GaugeRatio_0점01_GaugePercent_1이다()
    {
        // 준비: 새 Fever다.
        Fever fever = CreateCharged(0);

        // 실행: 한 번 채운다.
        bool result = fever.TryCharge();

        // 확인: 성공하고 클릭 1, 게이지 0.01, 1%다.
        Assert.That(result, Is.True);
        Assert.That(fever.ChargedClicks, Is.EqualTo(1));
        Assert.That(fever.GaugeRatio, Is.EqualTo(0.01f).Within(RatioTolerance));
        Assert.That(fever.GaugePercent, Is.EqualTo(1));
    }

    [Test]
    public void 새_Fever에서_50번_부르면_50번_모두_true이고_ChargedClicks_50_GaugeRatio_0점5_GaugePercent_50이다()
    {
        // 준비: 새 Fever다.
        Fever fever = CreateCharged(0);

        // 실행: 50번 채우며 성공한 횟수를 센다.
        int successCount = 0;
        for (int i = 0; i < 50; i++)
        {
            if (fever.TryCharge())
            {
                successCount++;
            }
        }

        // 확인: 50번 모두 성공하고 클릭 50, 게이지 0.5, 50%다.
        Assert.That(successCount, Is.EqualTo(50));
        Assert.That(fever.ChargedClicks, Is.EqualTo(50));
        Assert.That(fever.GaugeRatio, Is.EqualTo(0.5f).Within(RatioTolerance));
        Assert.That(fever.GaugePercent, Is.EqualTo(50));
    }

    [Test]
    public void IReadOnlyFever_3번_채운_Fever를_IReadOnlyFever로_읽으면_ChargedClicks_3_RequiredClicks_100_GaugeRatio_0점03_GaugePercent_3_IsActive_false_DamageMultiplier_1이다()
    {
        // 준비: 3번 채운 Fever를 읽기 전용 인터페이스로 본다.
        IReadOnlyFever readOnly = CreateCharged(3);

        // 실행·확인: 여섯 값이 모두 맞다.
        Assert.That(readOnly.ChargedClicks, Is.EqualTo(3));
        Assert.That(readOnly.RequiredClicks, Is.EqualTo(100));
        Assert.That(readOnly.GaugeRatio, Is.EqualTo(0.03f).Within(RatioTolerance));
        Assert.That(readOnly.GaugePercent, Is.EqualTo(3));
        Assert.That(readOnly.IsActive, Is.False);
        Assert.That(readOnly.DamageMultiplier, Is.EqualTo(1d));
    }

    [Test]
    public void TryCharge_99번_채운_Fever에서_한_번_더_부르면_true를_돌려주고_IsActive_true_RemainingSeconds_15_ChargedClicks_100_GaugeRatio_1_GaugePercent_100이다()
    {
        // 준비: 99번 채운 Fever다.
        Fever fever = CreateCharged(99);

        // 실행: 한 번 더 채운다.
        bool result = fever.TryCharge();

        // 확인: 성공하고 피버가 켜지며 남은 시간 15, 클릭 100, 게이지 1, 100%다.
        Assert.That(result, Is.True);
        Assert.That(fever.IsActive, Is.True);
        Assert.That(fever.RemainingSeconds, Is.EqualTo(15f));
        Assert.That(fever.ChargedClicks, Is.EqualTo(100));
        Assert.That(fever.GaugeRatio, Is.EqualTo(1f).Within(RatioTolerance));
        Assert.That(fever.GaugePercent, Is.EqualTo(100));
    }

    [Test]
    public void DamageMultiplier_99번_채운_Fever에서_TryCharge_전에_읽으면_1이고_TryCharge를_부른_뒤_다시_읽으면_2다()
    {
        // 준비: 99번 채운 Fever다.
        Fever fever = CreateCharged(99);

        // 실행: 충전 전에 배율을 읽고, 한 번 더 채운 뒤 다시 읽는다.
        double before = fever.DamageMultiplier;
        fever.TryCharge();
        double after = fever.DamageMultiplier;

        // 확인: 처음은 1, 나중은 2다.
        Assert.That(before, Is.EqualTo(1d));
        Assert.That(after, Is.EqualTo(2d));
    }

    [Test]
    public void 배율이_3인_기획_값_FeverSpec100_15f_3으로_100번_채워_피버를_켜면_3이다()
    {
        // 준비: 배율이 3인 기획 값으로 만든 Fever를 100번 채워 피버를 켠다.
        Fever fever = CreateCharged(new FeverSpec(100, 15f, 3), 100);

        // 실행: 배율을 읽는다.
        double multiplier = fever.DamageMultiplier;

        // 확인: 3이다.
        Assert.That(multiplier, Is.EqualTo(3d));
    }

    [Test]
    public void 기획_값100_15_2으로_만들면_RemainingSeconds_0_DurationSeconds_15다()
    {
        // 준비: 기획 값(100 / 15 / 2)이다.
        var spec = new FeverSpec(100, 15f, 2);

        // 실행: Fever를 만든다.
        var fever = new Fever(spec);

        // 확인: 남은 시간 0, 피버 시간 15다.
        Assert.That(fever.RemainingSeconds, Is.EqualTo(0f));
        Assert.That(fever.DurationSeconds, Is.EqualTo(15f));
    }

    [Test]
    public void 피버_중인_Fever를_IReadOnlyFever로_읽으면_IsActive_true_RemainingSeconds_15_DurationSeconds_15_DamageMultiplier_2_ChargedClicks_100이다()
    {
        // 준비: 100번 채워 피버 중인 Fever를 읽기 전용 인터페이스로 본다.
        IReadOnlyFever readOnly = CreateCharged(100);

        // 실행·확인: 다섯 값이 모두 맞다.
        Assert.That(readOnly.IsActive, Is.True);
        Assert.That(readOnly.RemainingSeconds, Is.EqualTo(15f));
        Assert.That(readOnly.DurationSeconds, Is.EqualTo(15f));
        Assert.That(readOnly.DamageMultiplier, Is.EqualTo(2d));
        Assert.That(readOnly.ChargedClicks, Is.EqualTo(100));
    }

    // ---- 경계 ----

    [Test]
    public void TryCharge_99번_채운_Fever에서_한_번_더_부르면_true를_돌려주고_ChargedClicks_100_GaugeRatio_1_GaugePercent_100이다()
    {
        // 준비: 99번 채운 Fever다.
        Fever fever = CreateCharged(99);

        // 실행: 한 번 더 채운다.
        bool result = fever.TryCharge();

        // 확인: 성공하고 클릭 100, 게이지 1, 100%다.
        Assert.That(result, Is.True);
        Assert.That(fever.ChargedClicks, Is.EqualTo(100));
        Assert.That(fever.GaugeRatio, Is.EqualTo(1f).Within(RatioTolerance));
        Assert.That(fever.GaugePercent, Is.EqualTo(100));
    }

    [Test]
    public void TryCharge_100번_채운_Fever에서_한_번_더_부르면_false를_돌려주고_ChargedClicks_100_GaugeRatio_1_GaugePercent_100_그대로다()
    {
        // 준비: 100번 채운 Fever다.
        Fever fever = CreateCharged(100);

        // 실행: 한 번 더 채운다.
        bool result = fever.TryCharge();

        // 확인: 실패하고 클릭 100, 게이지 1, 100% 그대로다.
        Assert.That(result, Is.False);
        Assert.That(fever.ChargedClicks, Is.EqualTo(100));
        Assert.That(fever.GaugeRatio, Is.EqualTo(1f).Within(RatioTolerance));
        Assert.That(fever.GaugePercent, Is.EqualTo(100));
    }

    [Test]
    public void 기획_값_FeverSpec3_15f_2에서_1번_채우면_33_2번_채우면_66내림_3번_채우면_100이다()
    {
        // 준비: 필요 클릭 수가 3인 Fever다.
        var fever = new Fever(new FeverSpec(3, 15f, 2));

        // 실행·확인: 1번 채우면 33%다.
        fever.TryCharge();
        Assert.That(fever.GaugePercent, Is.EqualTo(33));

        // 실행·확인: 2번 채우면 66%(내림)다.
        fever.TryCharge();
        Assert.That(fever.GaugePercent, Is.EqualTo(66));

        // 실행·확인: 3번 채우면 100%다.
        fever.TryCharge();
        Assert.That(fever.GaugePercent, Is.EqualTo(100));
    }

    [Test]
    public void 필요_클릭_수가_최솟값_1인_FeverSpec1_15f_2로_만들_수_있고_한_번_채우면_TryCharge가_true_GaugePercent_100이며_다음_TryCharge는_false다()
    {
        // 준비: 필요 클릭 수가 1인 Fever를 만든다.
        var fever = new Fever(new FeverSpec(1, 15f, 2));

        // 실행: 한 번 채운다.
        bool first = fever.TryCharge();

        // 확인: 성공하고 100%다.
        Assert.That(first, Is.True);
        Assert.That(fever.GaugePercent, Is.EqualTo(100));

        // 실행·확인: 다음 충전은 실패한다.
        Assert.That(fever.TryCharge(), Is.False);
    }

    [Test]
    public void 피버_시간이_0보다_조금_큰_0점01_배율이_1보다_조금_큰_1점01인_FeverSpec100_0점01f_1점01로_예외_없이_만들_수_있다()
    {
        // 준비: 피버 시간 0.01초, 배율 1.01인 기획 값이다.
        var spec = new FeverSpec(100, 0.01f, 1.01);

        // 실행·확인: 예외 없이 만들어진다.
        Assert.DoesNotThrow(() => new Fever(spec));
    }

    [Test]
    public void TryCharge_98번_채운_Fever에서_한_번_더_부르면99번째_true를_돌려주고_IsActive_false_RemainingSeconds_0_DamageMultiplier_1_GaugePercent_99다()
    {
        // 준비: 98번 채운 Fever다.
        Fever fever = CreateCharged(98);

        // 실행: 99번째로 채운다.
        bool result = fever.TryCharge();

        // 확인: 성공하지만 피버는 꺼진 채로 남은 시간 0, 배율 1, 99%다.
        Assert.That(result, Is.True);
        Assert.That(fever.IsActive, Is.False);
        Assert.That(fever.RemainingSeconds, Is.EqualTo(0f));
        Assert.That(fever.DamageMultiplier, Is.EqualTo(1d));
        Assert.That(fever.GaugePercent, Is.EqualTo(99));
    }

    [Test]
    public void 필요_클릭_수가_최솟값_1인_FeverSpec1_15f_2에서_한_번_부르면_true를_돌려주고_IsActive_true_RemainingSeconds_15_DamageMultiplier_2다()
    {
        // 준비: 필요 클릭 수가 1인 Fever다.
        var fever = new Fever(new FeverSpec(1, 15f, 2));

        // 실행: 한 번 채운다.
        bool result = fever.TryCharge();

        // 확인: 성공하고 피버가 켜지며 남은 시간 15, 배율 2다.
        Assert.That(result, Is.True);
        Assert.That(fever.IsActive, Is.True);
        Assert.That(fever.RemainingSeconds, Is.EqualTo(15f));
        Assert.That(fever.DamageMultiplier, Is.EqualTo(2d));
    }

    [Test]
    public void 피버_시간_0점01_배율_1점01인_FeverSpec100_0점01f_1점01로_100번_채우면_IsActive_true_RemainingSeconds_0점01_DurationSeconds_0점01_DamageMultiplier_1점01이다()
    {
        // 준비: 피버 시간 0.01초, 배율 1.01인 기획 값이다.
        var spec = new FeverSpec(100, 0.01f, 1.01);

        // 실행: 100번 채운다.
        Fever fever = CreateCharged(spec, 100);

        // 확인: 피버가 켜지고 남은 시간 0.01, 피버 시간 0.01, 배율 1.01이다.
        Assert.That(fever.IsActive, Is.True);
        Assert.That(fever.RemainingSeconds, Is.EqualTo(0.01f));
        Assert.That(fever.DurationSeconds, Is.EqualTo(0.01f));
        Assert.That(fever.DamageMultiplier, Is.EqualTo(1.01d));
    }

    // ---- 예외 ----

    [Test]
    public void spec이_null이면_ArgumentNullException이_난다()
    {
        // 실행·확인: 기획 값 없이 만들면 막는다.
        Assert.Throws<ArgumentNullException>(() => new Fever(null));
    }

    [Test]
    public void 필요_클릭_수가_0인_FeverSpec0_15f_2이면_ArgumentException이_난다()
    {
        // 준비: 필요 클릭 수가 0인 기획 값이다.
        var spec = new FeverSpec(0, 15f, 2);

        // 실행·확인: 만들면 막는다.
        Assert.Throws<ArgumentException>(() => new Fever(spec));
    }

    [Test]
    public void 필요_클릭_수가_음수_1인_FeverSpec음수_1_15f_2이면_ArgumentException이_난다()
    {
        // 준비: 필요 클릭 수가 -1인 기획 값이다.
        var spec = new FeverSpec(-1, 15f, 2);

        // 실행·확인: 만들면 막는다.
        Assert.Throws<ArgumentException>(() => new Fever(spec));
    }

    [Test]
    public void 피버_시간이_0인_FeverSpec100_0f_2이면_ArgumentException이_난다()
    {
        // 준비: 피버 시간이 0인 기획 값이다.
        var spec = new FeverSpec(100, 0f, 2);

        // 실행·확인: 만들면 막는다.
        Assert.Throws<ArgumentException>(() => new Fever(spec));
    }

    [Test]
    public void 피버_시간이_음수_1인_FeverSpec100_음수_1f_2이면_ArgumentException이_난다()
    {
        // 준비: 피버 시간이 -1인 기획 값이다.
        var spec = new FeverSpec(100, -1f, 2);

        // 실행·확인: 만들면 막는다.
        Assert.Throws<ArgumentException>(() => new Fever(spec));
    }

    [Test]
    public void 피버_시간이_NaN인_FeverSpec100_floatNaN_2이면_ArgumentException이_난다()
    {
        // 준비: 피버 시간이 NaN인 기획 값이다.
        var spec = new FeverSpec(100, float.NaN, 2);

        // 실행·확인: 만들면 막는다.
        Assert.Throws<ArgumentException>(() => new Fever(spec));
    }

    [Test]
    public void 배율이_1인_FeverSpec100_15f_1이면_ArgumentException이_난다()
    {
        // 준비: 배율이 1인 기획 값이다.
        var spec = new FeverSpec(100, 15f, 1);

        // 실행·확인: 만들면 막는다.
        Assert.Throws<ArgumentException>(() => new Fever(spec));
    }

    [Test]
    public void 배율이_0점5인_FeverSpec100_15f_0점5이면_ArgumentException이_난다()
    {
        // 준비: 배율이 0.5인 기획 값이다.
        var spec = new FeverSpec(100, 15f, 0.5);

        // 실행·확인: 만들면 막는다.
        Assert.Throws<ArgumentException>(() => new Fever(spec));
    }

    [Test]
    public void 배율이_NaN인_FeverSpec100_15f_doubleNaN이면_ArgumentException이_난다()
    {
        // 준비: 배율이 NaN인 기획 값이다.
        var spec = new FeverSpec(100, 15f, double.NaN);

        // 실행·확인: 만들면 막는다.
        Assert.Throws<ArgumentException>(() => new Fever(spec));
    }

    [Test]
    public void 피버_중인_Fever에서_부르면_false를_돌려주고_ChargedClicks_100_RemainingSeconds_15_IsActive_true_DamageMultiplier_2_그대로다()
    {
        // 준비: 100번 채워 피버 중인 Fever다.
        Fever fever = CreateCharged(100);

        // 실행: 한 번 더 채운다.
        bool result = fever.TryCharge();

        // 확인: 실패하고 클릭 100, 남은 시간 15, 켜짐, 배율 2 그대로다.
        Assert.That(result, Is.False);
        Assert.That(fever.ChargedClicks, Is.EqualTo(100));
        Assert.That(fever.RemainingSeconds, Is.EqualTo(15f));
        Assert.That(fever.IsActive, Is.True);
        Assert.That(fever.DamageMultiplier, Is.EqualTo(2d));
    }

    [Test]
    public void 피버_중인_Fever에서_10번_더_부르면_10번_모두_false이고_ChargedClicks_100_GaugePercent_100_RemainingSeconds_15_그대로다()
    {
        // 준비: 100번 채워 피버 중인 Fever다.
        Fever fever = CreateCharged(100);

        // 실행: 10번 더 채우며 실패한 횟수를 센다.
        int failCount = 0;
        for (int i = 0; i < 10; i++)
        {
            if (!fever.TryCharge())
            {
                failCount++;
            }
        }

        // 확인: 10번 모두 실패하고 클릭 100, 100%, 남은 시간 15 그대로다.
        Assert.That(failCount, Is.EqualTo(10));
        Assert.That(fever.ChargedClicks, Is.EqualTo(100));
        Assert.That(fever.GaugePercent, Is.EqualTo(100));
        Assert.That(fever.RemainingSeconds, Is.EqualTo(15f));
    }
}
