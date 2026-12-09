using System;
using NUnit.Framework;

// RouletteDraw의 기본값 6칸과 가중치 누적 비교 뽑기(Pick)를 확인하는 테스트.
public class RouletteDrawTests
{
    private static readonly int[] DefaultWeights = { 35, 25, 20, 12, 6, 2 };

    [TestCase(0, 0)]
    [TestCase(34, 0)]
    [TestCase(35, 1)]
    [TestCase(59, 1)]
    [TestCase(60, 2)]
    [TestCase(79, 2)]
    [TestCase(80, 3)]
    [TestCase(91, 3)]
    [TestCase(92, 4)]
    [TestCase(97, 4)]
    [TestCase(98, 5)]
    [TestCase(99, 5)]
    public void 기본_가중치에서_roll의_경계값마다_누적_규칙대로_칸을_고른다(int roll, int expected)
    {
        // 실행·확인: 누적 가중치보다 처음 작아지는 칸을 고른다.
        Assert.That(RouletteDraw.Pick(DefaultWeights, roll), Is.EqualTo(expected));
    }

    [TestCase(0, 0)]
    [TestCase(1, 1)]
    [TestCase(5, 5)]
    public void 합이_100이_아닌_같은_가중치에서도_누적_규칙대로_칸을_고른다(int roll, int expected)
    {
        // 준비: 가중치 1/1/1/1/1/1(합 6)이다.
        int[] weights = { 1, 1, 1, 1, 1, 1 };

        // 실행·확인: roll과 같은 번호의 칸을 고른다.
        Assert.That(RouletteDraw.Pick(weights, roll), Is.EqualTo(expected));
    }

    [Test]
    public void roll이_가중치_합_이상이면_예외를_던진다()
    {
        // 실행·확인: 합 100에서 roll 100은 잘못 부른 것이다.
        Assert.Throws<ArgumentOutOfRangeException>(() => RouletteDraw.Pick(DefaultWeights, 100));
    }

    [Test]
    public void 기본값_칸은_젬이고_개수와_가중치가_스펙_2장과_같다()
    {
        // 준비: 스펙 2장의 기본값이다.
        int[] amounts = { 5, 10, 15, 25, 50, 100 };

        // 실행·확인: 칸마다 젬과 같은 번호의 개수·가중치다.
        for (int i = 0; i < RouletteDraw.SlotCount; i++)
        {
            RouletteSlotSpec slot = RouletteDraw.GetDefaultSlot(i);
            Assert.That(slot.CurrencyType, Is.EqualTo(CurrencyType.Gem), $"{i}번 칸 재화");
            Assert.That(slot.Amount, Is.EqualTo(amounts[i]), $"{i}번 칸 개수");
            Assert.That(slot.Weight, Is.EqualTo(DefaultWeights[i]), $"{i}번 칸 가중치");
        }
    }
}
