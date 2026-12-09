using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// RouletteManager의 KST 날짜 판정과 RefreshDate(날짜 변경 감지·알림)를 가짜 시계와 가짜 저장소로 확인하는 테스트.
public class RouletteManagerDateTests
{
    // KST 12월 9일
    private static readonly DateTime Dec9 = new DateTime(2026, 12, 9);

    // UTC 12월 9일 14:59은 KST 12월 9일 23:59, UTC 15:00은 KST 12월 10일 00:00이다
    private static readonly DateTime BeforeMidnightUtc = new DateTime(2026, 12, 9, 14, 59, 0);
    private static readonly DateTime MidnightUtc = new DateTime(2026, 12, 9, 15, 0, 0);

    private GameObject _gameObject;
    private RouletteManager _manager;
    private FakeRouletteRepository _repository;
    private FakeClock _clock;
    private List<string> _events;

    // 불러올 상태와 시계로 매니저를 초기화하고 이벤트를 순서대로 기록한다
    private void InitializeManager(Roulette loaded, DateTime utcNow)
    {
        _repository = new FakeRouletteRepository(loaded);
        _clock = new FakeClock(utcNow);
        _manager.Initialize(RouletteTestSlots.Defaults(), 3, 3f, _repository, _clock);
        _manager.OnDayChanged += () => _events.Add("Day");
        _manager.OnRouletteChanged += _ => _events.Add("Roulette");
    }

    [SetUp]
    public void SetUp()
    {
        // EditMode에서는 Awake가 불리지 않으므로 씬 없이 컴포넌트만 붙인다
        _gameObject = new GameObject("RouletteManagerDateTest");
        _manager = _gameObject.AddComponent<RouletteManager>();
        _events = new List<string>();
    }

    [TearDown]
    public void TearDown()
    {
        // 테스트가 만든 GameObject를 지운다
        UnityEngine.Object.DestroyImmediate(_gameObject);
    }

    [Test]
    public void 어제_다_쓴_기록으로_오늘_불러오면_3번이고_돌릴_수_있다()
    {
        // 실행: 12월 8일 0번 남은 기록을 12월 9일에 불러온다.
        InitializeManager(new Roulette(3, 0, Dec9.AddDays(-1)), Dec9);

        // 확인: 3번이고 돌릴 수 있다.
        Assert.That(_manager.RemainingToday, Is.EqualTo(3));
        Assert.That(_manager.CanSpinToday, Is.True);
    }

    [Test]
    public void 어제_한_번만_돌린_기록으로_오늘_불러오면_3번이다()
    {
        // 실행: 12월 8일 2번 남은 기록을 12월 9일에 불러온다.
        InitializeManager(new Roulette(3, 2, Dec9.AddDays(-1)), Dec9);

        // 확인: 남은 2번은 넘어오지 않는다.
        Assert.That(_manager.RemainingToday, Is.EqualTo(3));
    }

    [Test]
    public void 마지막으로_돌린_날짜가_미래인_기록으로_불러와도_오류_없이_3번이고_돌릴_수_있다()
    {
        // 실행: 12월 10일 0번 남은 기록을 12월 9일에 불러온다.
        InitializeManager(new Roulette(3, 0, Dec9.AddDays(1)), Dec9);

        // 확인: 3번이고 돌리면 2번이 남는다.
        Assert.That(_manager.RemainingToday, Is.EqualTo(3));
        Assert.That(_manager.TrySpin(out _), Is.True);
        Assert.That(_manager.RemainingToday, Is.EqualTo(2));
    }

    [Test]
    public void KST_23시_59분에_1번_남았으면_자정에_RefreshDate하면_3번이고_이벤트가_한_번씩_차례로_나간다()
    {
        // 준비: KST 12월 9일 23:59에 오늘 1번 남은 기록이다.
        InitializeManager(new Roulette(3, 1, Dec9), BeforeMidnightUtc);
        Assert.That(_manager.RemainingToday, Is.EqualTo(1));

        // 실행: 시계를 KST 12월 10일 00:00으로 옮기고 날짜를 다시 확인한다.
        _clock.UtcNow = MidnightUtc;
        bool changed = _manager.RefreshDate();

        // 확인: 바뀌었고, 3번이고, OnDayChanged → OnRouletteChanged 순서로 한 번씩 나갔다.
        Assert.That(changed, Is.True);
        Assert.That(_manager.RemainingToday, Is.EqualTo(3));
        Assert.That(_manager.CanSpinToday, Is.True);
        Assert.That(_events, Is.EqualTo(new[] { "Day", "Roulette" }));
    }

    [Test]
    public void 날짜가_바뀌어도_RefreshDate는_저장하지_않는다()
    {
        // 준비: KST 23:59에 0번 남은 기록이다.
        InitializeManager(new Roulette(3, 0, Dec9), BeforeMidnightUtc);

        // 실행: 자정으로 옮기고 날짜를 다시 확인한다.
        _clock.UtcNow = MidnightUtc;
        _manager.RefreshDate();

        // 확인: 저장할 것이 없다(오늘 남은 횟수는 날짜 비교로 정해진다).
        Assert.That(_repository.SaveCount, Is.EqualTo(0));
    }

    [Test]
    public void 날짜가_그대로면_RefreshDate를_두_번_불러도_거짓이고_이벤트가_없다()
    {
        // 준비: KST 23:59다.
        InitializeManager(new Roulette(3, 1, Dec9), BeforeMidnightUtc);

        // 실행: 같은 날에 두 번 확인한다.
        bool first = _manager.RefreshDate();
        bool second = _manager.RefreshDate();

        // 확인: 둘 다 거짓이고 이벤트가 없다.
        Assert.That(first, Is.False);
        Assert.That(second, Is.False);
        Assert.That(_events, Is.Empty);
    }

    [Test]
    public void 날짜가_바뀐_뒤_RefreshDate를_연달아_두_번_불러도_이벤트는_한_번만_나간다()
    {
        // 준비: KST 23:59에서 자정으로 옮긴다.
        InitializeManager(new Roulette(3, 0, Dec9), BeforeMidnightUtc);
        _clock.UtcNow = MidnightUtc;

        // 실행: 포커스·일시정지 복귀처럼 두 번 연달아 확인한다.
        bool first = _manager.RefreshDate();
        bool second = _manager.RefreshDate();

        // 확인: 첫 번째만 참이고 이벤트는 한 번씩이다.
        Assert.That(first, Is.True);
        Assert.That(second, Is.False);
        Assert.That(_events, Is.EqualTo(new[] { "Day", "Roulette" }));
    }

    [Test]
    public void UTC_15시를_기준으로_KST_날짜가_바뀐다()
    {
        // 준비: UTC 14:59(KST 23:59)에 오늘 0번 남은 기록이다.
        InitializeManager(new Roulette(3, 0, Dec9), BeforeMidnightUtc);
        Assert.That(_manager.CanSpinToday, Is.False);

        // 실행·확인: UTC 15:00(KST 다음 날 00:00)이 되면 기기 시간대와 상관없이 다음 날로 본다.
        _clock.UtcNow = MidnightUtc;
        Assert.That(_manager.CanSpinToday, Is.True);
    }

    [Test]
    public void 초기화_전에_RefreshDate를_부르면_예외_없이_거짓이고_이벤트가_없다()
    {
        // 준비: 초기화하지 않은 매니저에 이벤트만 구독한다.
        _manager.OnDayChanged += () => _events.Add("Day");

        // 실행·확인: 거짓이고 이벤트가 없다.
        Assert.That(_manager.RefreshDate(), Is.False);
        Assert.That(_events, Is.Empty);
    }
}
