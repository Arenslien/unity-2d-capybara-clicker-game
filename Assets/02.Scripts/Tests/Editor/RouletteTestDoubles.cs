using System;
using System.Collections.Generic;

// 룰렛 매니저·유스케이스 테스트가 함께 쓰는 가짜 저장소. 불러올 상태를 테스트가 정하고, 저장 호출을 기록한다.
public class FakeRouletteRepository : IRouletteRepository
{
    private readonly Roulette _loaded;

    // Load가 받은 하루 횟수
    public int? LoadedDailySpins { get; private set; }

    // Save가 불린 순간의 값(매니저가 들고 있는 엔티티는 나중에 바뀌므로 복사해 둔다)
    public List<(int RemainingSpins, DateTime? LastSpinDate)> Saved { get; } = new List<(int, DateTime?)>();

    public int SaveCount => Saved.Count;

    // null이면 하루 횟수로 빈 기록을 만들어 돌려준다
    public FakeRouletteRepository(Roulette loaded = null)
    {
        _loaded = loaded;
    }

    public Roulette Load(int dailySpins)
    {
        // 받은 하루 횟수를 기록하고 테스트가 정한 상태를 돌려준다
        LoadedDailySpins = dailySpins;
        return _loaded ?? Roulette.CreateEmpty(dailySpins);
    }

    public void Save(Roulette roulette)
    {
        // 호출 순간의 두 값을 복사해 기록한다
        Saved.Add((roulette.RemainingSpins, roulette.LastSpinDate));
    }
}

// 룰렛 테스트가 함께 쓰는 기획 값 만들기
public static class RouletteTestSlots
{
    // 스펙 2장의 기본값 6칸(젬 5/10/15/25/50/100, 가중치 35/25/20/12/6/2)
    public static List<RouletteSlotSpec> Defaults()
    {
        return new List<RouletteSlotSpec>
        {
            new RouletteSlotSpec(CurrencyType.Gem, 5, 35),
            new RouletteSlotSpec(CurrencyType.Gem, 10, 25),
            new RouletteSlotSpec(CurrencyType.Gem, 15, 20),
            new RouletteSlotSpec(CurrencyType.Gem, 25, 12),
            new RouletteSlotSpec(CurrencyType.Gem, 50, 6),
            new RouletteSlotSpec(CurrencyType.Gem, 100, 2),
        };
    }
}
