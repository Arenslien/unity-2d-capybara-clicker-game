using System;
using System.Collections.Generic;

// 룰렛 기본값(6칸, 하루 횟수, 회전 시간)과 가중치 누적 비교로 칸을 고르는 규칙.
public static class RouletteDraw
{
    public const int SlotCount = 6;
    public const int DefaultDailySpins = 3;
    public const float DefaultSpinDurationSeconds = 3f;

    private static readonly int[] DefaultAmounts = { 5, 10, 15, 25, 50, 100 };
    private static readonly int[] DefaultWeights = { 35, 25, 20, 12, 6, 2 };

    public static RouletteSlotSpec GetDefaultSlot(int index)
    {
        // 기본값은 젬이고, 개수와 가중치는 같은 칸 번호의 기본값이다
        return new RouletteSlotSpec(CurrencyType.Gem, DefaultAmounts[index], DefaultWeights[index]);
    }

    public static int Pick(IReadOnlyList<int> weights, int roll)
    {
        // 가중치가 없으면 고를 수 없다
        if (weights == null || weights.Count == 0)
        {
            throw new ArgumentException("가중치가 하나 이상 있어야 합니다.", nameof(weights));
        }

        // 칸 0부터 누적 가중치를 더해 가며, roll이 처음 누적값보다 작아지는 칸을 고른다
        int cumulative = 0;
        for (int i = 0; i < weights.Count; i++)
        {
            cumulative += weights[i];
            if (roll < cumulative) return i;
        }

        // roll이 가중치 합 이상이면 잘못 부른 것이다
        throw new ArgumentOutOfRangeException(nameof(roll), roll, $"roll은 0 이상 가중치 합({cumulative}) 미만이어야 합니다.");
    }
}
