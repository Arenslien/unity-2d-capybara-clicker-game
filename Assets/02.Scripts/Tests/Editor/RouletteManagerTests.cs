using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

// RouletteManager의 기획 값 검사(잘못된 값은 기본값으로 바꾸고 에러 로그), 돌리기 기록·저장·변경 알림을 가짜 시계와 가짜 저장소로 확인하는 테스트.
public class RouletteManagerTests
{
    // UTC 00:00은 KST 같은 날 09:00이다
    private static readonly DateTime Today = new DateTime(2026, 12, 9);

    private GameObject _gameObject;
    private RouletteManager _manager;
    private FakeRouletteRepository _repository;
    private List<IReadOnlyRoulette> _changed;

    // 칸·하루 횟수·회전 시간과 불러올 상태로 매니저를 초기화한다
    private void InitializeManager(IReadOnlyList<RouletteSlotSpec> slots, int dailySpins = 3, float spinDuration = 3f, Roulette loaded = null)
    {
        _repository = new FakeRouletteRepository(loaded);
        _manager.Initialize(slots, dailySpins, spinDuration, _repository, new FakeClock(Today));
    }

    private static void AssertSlot(RouletteSlotSpec slot, CurrencyType type, int amount, int weight)
    {
        Assert.That(slot.CurrencyType, Is.EqualTo(type));
        Assert.That(slot.Amount, Is.EqualTo(amount));
        Assert.That(slot.Weight, Is.EqualTo(weight));
    }

    private static void ExpectError(string pattern)
    {
        LogAssert.Expect(LogType.Error, new Regex(pattern));
    }

    [SetUp]
    public void SetUp()
    {
        // EditMode에서는 Awake가 불리지 않으므로 씬 없이 컴포넌트만 붙인다
        _gameObject = new GameObject("RouletteManagerTest");
        _manager = _gameObject.AddComponent<RouletteManager>();
        _changed = new List<IReadOnlyRoulette>();
        _manager.OnRouletteChanged += _changed.Add;
    }

    [TearDown]
    public void TearDown()
    {
        // 테스트가 만든 GameObject를 지운다
        UnityEngine.Object.DestroyImmediate(_gameObject);
    }

    // ---- 기획 값 검사 ----

    [Test]
    public void 기본값_6칸이면_그대로_쓰고_에러_로그가_없다()
    {
        // 실행: 기본값 6칸으로 초기화한다.
        InitializeManager(RouletteTestSlots.Defaults());

        // 확인: 6칸이 기본값 그대로이고 하루 횟수·회전 시간도 그대로다.
        int[] amounts = { 5, 10, 15, 25, 50, 100 };
        int[] weights = { 35, 25, 20, 12, 6, 2 };
        Assert.That(_manager.Slots.Count, Is.EqualTo(6));
        for (int i = 0; i < 6; i++)
        {
            AssertSlot(_manager.Slots[i], CurrencyType.Gem, amounts[i], weights[i]);
        }
        Assert.That(_manager.DailySpins, Is.EqualTo(3));
        Assert.That(_manager.SpinDurationSeconds, Is.EqualTo(3f));
        LogAssert.NoUnexpectedReceived();
    }

    [Test]
    public void 골드_개수_0_가중치_20인_2번_칸은_젬_15_20으로_바뀌고_에러_로그가_1개_나온다()
    {
        // 준비: 2번 칸만 "골드 / 개수 0 / 가중치 20"이다.
        List<RouletteSlotSpec> slots = RouletteTestSlots.Defaults();
        slots[2] = new RouletteSlotSpec(CurrencyType.Gold, 0, 20);
        ExpectError(@"\[2번 칸\]");

        // 실행: 초기화한다.
        InitializeManager(slots);

        // 확인: 2번 칸은 "젬 / 15 / 20"이고 다른 에러 로그는 없다.
        AssertSlot(_manager.Slots[2], CurrencyType.Gem, 15, 20);
        LogAssert.NoUnexpectedReceived();
    }

    [Test]
    public void 가중치_0_가중치_음수_개수_음수인_칸만_같은_번호의_기본값으로_바뀐다()
    {
        // 준비: 0번은 가중치 0, 3번은 가중치 음수, 5번은 개수 음수이고, 1번은 골드 30·가중치 10인 정상 칸이다.
        List<RouletteSlotSpec> slots = RouletteTestSlots.Defaults();
        slots[0] = new RouletteSlotSpec(CurrencyType.Gem, 5, 0);
        slots[1] = new RouletteSlotSpec(CurrencyType.Gold, 30, 10);
        slots[3] = new RouletteSlotSpec(CurrencyType.Gem, 25, -1);
        slots[5] = new RouletteSlotSpec(CurrencyType.Gem, -100, 2);
        ExpectError(@"\[0번 칸\]");
        ExpectError(@"\[3번 칸\]");
        ExpectError(@"\[5번 칸\]");

        // 실행: 초기화한다.
        InitializeManager(slots);

        // 확인: 잘못된 칸만 기본값이고 정상 칸은 그대로다.
        AssertSlot(_manager.Slots[0], CurrencyType.Gem, 5, 35);
        AssertSlot(_manager.Slots[1], CurrencyType.Gold, 30, 10);
        AssertSlot(_manager.Slots[3], CurrencyType.Gem, 25, 12);
        AssertSlot(_manager.Slots[5], CurrencyType.Gem, 100, 2);
        LogAssert.NoUnexpectedReceived();
    }

    [Test]
    public void 여섯_칸_모두_잘못된_값이면_여섯_칸_모두_기본값이_된다()
    {
        // 준비: 모든 칸이 개수 0·가중치 0이다.
        var slots = new List<RouletteSlotSpec>();
        for (int i = 0; i < 6; i++)
        {
            slots.Add(new RouletteSlotSpec(CurrencyType.Gold, 0, 0));
            ExpectError($@"\[{i}번 칸\]");
        }

        // 실행: 초기화한다.
        InitializeManager(slots);

        // 확인: 모든 칸이 기본값이고 돌리기가 막히지 않는다.
        for (int i = 0; i < 6; i++)
        {
            RouletteSlotSpec expected = RouletteDraw.GetDefaultSlot(i);
            AssertSlot(_manager.Slots[i], expected.CurrencyType, expected.Amount, expected.Weight);
        }
        Assert.That(_manager.TrySpin(out _), Is.True);
    }

    [Test]
    public void 재화가_골드_젬이_아닌_칸은_기본값으로_바뀐다()
    {
        // 준비: 4번 칸이 루비다.
        List<RouletteSlotSpec> slots = RouletteTestSlots.Defaults();
        slots[4] = new RouletteSlotSpec(CurrencyType.Ruby, 50, 6);
        ExpectError(@"\[4번 칸\]");

        // 실행: 초기화한다.
        InitializeManager(slots);

        // 확인: 4번 칸은 젬 50·가중치 6이다.
        AssertSlot(_manager.Slots[4], CurrencyType.Gem, 50, 6);
    }

    [Test]
    public void 칸이_4개면_모자란_칸을_기본값으로_채우고_에러_로그를_남긴다()
    {
        // 준비: 앞 4칸만 골드 1·가중치 1로 둔다.
        var slots = new List<RouletteSlotSpec>();
        for (int i = 0; i < 4; i++)
        {
            slots.Add(new RouletteSlotSpec(CurrencyType.Gold, 1, 1));
        }
        ExpectError("6개여야");

        // 실행: 초기화한다.
        InitializeManager(slots);

        // 확인: 6칸이고, 앞 4칸은 그대로, 뒤 2칸은 기본값이다.
        Assert.That(_manager.Slots.Count, Is.EqualTo(6));
        AssertSlot(_manager.Slots[3], CurrencyType.Gold, 1, 1);
        AssertSlot(_manager.Slots[4], CurrencyType.Gem, 50, 6);
        AssertSlot(_manager.Slots[5], CurrencyType.Gem, 100, 2);
        LogAssert.NoUnexpectedReceived();
    }

    [Test]
    public void 칸이_8개면_남는_칸을_버리고_에러_로그를_남긴다()
    {
        // 준비: 기본값 6칸 뒤에 2칸을 더한다.
        List<RouletteSlotSpec> slots = RouletteTestSlots.Defaults();
        slots.Add(new RouletteSlotSpec(CurrencyType.Gold, 999, 99));
        slots.Add(new RouletteSlotSpec(CurrencyType.Gold, 999, 99));
        ExpectError("6개여야");

        // 실행: 초기화한다.
        InitializeManager(slots);

        // 확인: 6칸만 남고 마지막 칸은 기본값 그대로다.
        Assert.That(_manager.Slots.Count, Is.EqualTo(6));
        AssertSlot(_manager.Slots[5], CurrencyType.Gem, 100, 2);
        LogAssert.NoUnexpectedReceived();
    }

    [TestCase(0, 0f)]
    [TestCase(-1, -2f)]
    public void 하루_횟수와_회전_시간이_0_이하면_3번_3초로_바뀌고_에러_로그가_나온다(int dailySpins, float spinDuration)
    {
        // 준비: 두 값 모두 잘못되었다.
        ExpectError("하루 횟수");
        ExpectError("회전 시간");

        // 실행: 초기화한다.
        InitializeManager(RouletteTestSlots.Defaults(), dailySpins, spinDuration);

        // 확인: 3번·3초이고 저장소에도 3번으로 불러온다.
        Assert.That(_manager.DailySpins, Is.EqualTo(3));
        Assert.That(_manager.SpinDurationSeconds, Is.EqualTo(3f));
        Assert.That(_repository.LoadedDailySpins, Is.EqualTo(3));
        LogAssert.NoUnexpectedReceived();
    }

    [Test]
    public void 회전_시간은_기획_값을_따른다()
    {
        // 실행: 회전 시간 4.5초로 초기화한다.
        InitializeManager(RouletteTestSlots.Defaults(), 3, 4.5f);

        // 확인: 4.5초다.
        Assert.That(_manager.SpinDurationSeconds, Is.EqualTo(4.5f));
    }

    // ---- 돌리기 ----

    [Test]
    public void 처음_하는_계정은_오늘_3번_남았고_돌릴_수_있다()
    {
        // 실행: 기록 없이 초기화한다.
        InitializeManager(RouletteTestSlots.Defaults());

        // 확인: 3번 남았다.
        Assert.That(_manager.RemainingToday, Is.EqualTo(3));
        Assert.That(_manager.CanSpinToday, Is.True);
    }

    [Test]
    public void TrySpin이_성공하면_횟수가_1_줄고_저장되고_변경_알림이_한_번_나간다()
    {
        // 준비: 기록 없이 초기화한다.
        InitializeManager(RouletteTestSlots.Defaults());

        // 실행: 한 번 돌린다.
        bool spun = _manager.TrySpin(out RouletteSpinResult result);

        // 확인: 성공하고, 2번 남고, 저장 1번(2번·오늘), 알림 1번이다.
        Assert.That(spun, Is.True);
        Assert.That(_manager.RemainingToday, Is.EqualTo(2));
        Assert.That(_repository.SaveCount, Is.EqualTo(1));
        Assert.That(_repository.Saved[0], Is.EqualTo((2, (DateTime?)Today)));
        Assert.That(_changed.Count, Is.EqualTo(1));

        // 확인: 결과 칸은 0~5이고 보상은 그 칸의 보상이다.
        Assert.That(result.SlotIndex, Is.InRange(0, 5));
        Assert.That(result.Reward, Is.EqualTo(_manager.GetReward(result.SlotIndex)));
    }

    [Test]
    public void 여러_번_돌려도_결과_칸은_언제나_0부터_5다()
    {
        // 준비: 하루 횟수를 넉넉히 둔다.
        InitializeManager(RouletteTestSlots.Defaults(), 200);

        // 실행·확인: 200번 돌려도 범위를 벗어나지 않는다.
        for (int i = 0; i < 200; i++)
        {
            Assert.That(_manager.TrySpin(out RouletteSpinResult result), Is.True);
            Assert.That(result.SlotIndex, Is.InRange(0, 5));
        }
    }

    [Test]
    public void 오늘_0번_남았으면_TrySpin이_거짓이고_저장도_알림도_없다()
    {
        // 준비: 오늘 3번 다 쓴 기록이다.
        InitializeManager(RouletteTestSlots.Defaults(), loaded: new Roulette(3, 0, Today));

        // 실행: 돌린다.
        bool spun = _manager.TrySpin(out _);

        // 확인: 실패하고 아무것도 바뀌지 않는다.
        Assert.That(spun, Is.False);
        Assert.That(_manager.CanSpinToday, Is.False);
        Assert.That(_repository.SaveCount, Is.EqualTo(0));
        Assert.That(_changed.Count, Is.EqualTo(0));
    }

    [Test]
    public void 초기화하지_않았으면_돌릴_수_없다()
    {
        // 실행·확인: 로그인하지 않아 초기화되지 않은 매니저는 돌리기를 막는다.
        Assert.That(_manager.CanSpinToday, Is.False);
        Assert.That(_manager.TrySpin(out _), Is.False);
    }
}
