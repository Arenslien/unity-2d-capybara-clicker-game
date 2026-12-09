using System;

// 룰렛의 하루 횟수, 남은 횟수, 마지막으로 돌린 날짜를 들고 오늘 남은 횟수와 돌리기 규칙을 계산하는 엔티티.
// 날짜는 모두 KST 날짜(시각 없이 날짜만)로 다룬다.
public class Roulette : IReadOnlyRoulette
{
    public int DailySpins { get; }

    public int RemainingSpins { get; private set; }

    public DateTime? LastSpinDate { get; private set; }

    public Roulette(int dailySpins, int remainingSpins, DateTime? lastSpinDate)
    {
        // 하루 횟수는 1 이상이어야 한다
        if (dailySpins <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(dailySpins), dailySpins, "하루 횟수는 1 이상이어야 합니다.");
        }

        // 남은 횟수는 0부터 하루 횟수까지만 허용한다
        if (remainingSpins < 0 || remainingSpins > dailySpins)
        {
            throw new ArgumentOutOfRangeException(nameof(remainingSpins), remainingSpins, $"남은 횟수는 0부터 {dailySpins}까지여야 합니다.");
        }

        // 시각을 버리고 날짜만 들고 있는다
        DailySpins = dailySpins;
        RemainingSpins = remainingSpins;
        LastSpinDate = lastSpinDate?.Date;
    }

    public static Roulette CreateEmpty(int dailySpins)
    {
        // 한 번도 돌리지 않은 기록을 만든다
        return new Roulette(dailySpins, dailySpins, null);
    }

    public int GetRemaining(DateTime today)
    {
        // 마지막으로 돌린 날짜가 오늘이면 저장된 남은 횟수, 아니면(기록 없음·다른 날·미래) 하루 횟수다
        return LastSpinDate == today.Date ? RemainingSpins : DailySpins;
    }

    public bool CanSpin(DateTime today)
    {
        // 오늘 남은 횟수가 있어야 돌릴 수 있다
        return GetRemaining(today) > 0;
    }

    public bool TryUseSpin(DateTime today)
    {
        // 오늘 남은 횟수가 없으면 바꾸지 않는다
        int remaining = GetRemaining(today);
        if (remaining <= 0) return false;

        // 한 번 쓴 것으로 기록하고 오늘을 마지막으로 돌린 날짜로 남긴다
        RemainingSpins = remaining - 1;
        LastSpinDate = today.Date;
        return true;
    }
}
