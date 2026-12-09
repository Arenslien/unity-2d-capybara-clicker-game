using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// SpinRouletteUseCase가 돌리기 가능 확인, 돌리기 기록, 재화 더하기를 순서대로 묶는지 확인하는 테스트.
public class SpinRouletteUseCaseTests
{
    private static readonly DateTime Today = new DateTime(2026, 12, 9);

    private GameObject _gameObject;
    private RouletteManager _manager;
    private FakeRouletteRepository _repository;
    private List<(Currency Currency, int RemainingAtCall)> _added;

    // 불러올 상태로 매니저를 초기화한다
    private void InitializeManager(Roulette loaded = null)
    {
        _repository = new FakeRouletteRepository(loaded);
        _manager.Initialize(RouletteTestSlots.Defaults(), 3, 3f, _repository, new FakeClock(Today));
    }

    // 받은 재화와 그 순간의 남은 횟수를 쌓는 델리게이트로 유스케이스를 만든다
    private SpinRouletteUseCase CreateUseCase()
    {
        return new SpinRouletteUseCase(_manager, currency => _added.Add((currency, _manager.RemainingToday)));
    }

    [SetUp]
    public void SetUp()
    {
        // EditMode에서는 Awake가 불리지 않으므로 씬 없이 컴포넌트만 붙인다
        _gameObject = new GameObject("SpinRouletteUseCaseTest");
        _manager = _gameObject.AddComponent<RouletteManager>();
        _added = new List<(Currency, int)>();
    }

    [TearDown]
    public void TearDown()
    {
        // 테스트가 만든 GameObject를 지운다
        UnityEngine.Object.DestroyImmediate(_gameObject);
    }

    [Test]
    public void 성공하면_결과_칸의_보상이_한_번_더해지고_기록이_먼저_끝나_있다()
    {
        // 준비: 기록 없이 초기화한다.
        InitializeManager();

        // 실행: 돌린다.
        bool executed = CreateUseCase().Execute(out RouletteSpinResult result);

        // 확인: 성공하고, 결과 칸의 보상이 한 번 더해졌고, 더할 때 이미 횟수가 줄어 있었다.
        Assert.That(executed, Is.True);
        Assert.That(_added.Count, Is.EqualTo(1));
        Assert.That(_added[0].Currency, Is.EqualTo(_manager.GetReward(result.SlotIndex)));
        Assert.That(_added[0].Currency, Is.EqualTo(result.Reward));
        Assert.That(_added[0].RemainingAtCall, Is.EqualTo(2));
        Assert.That(_repository.SaveCount, Is.EqualTo(1));
    }

    [Test]
    public void 오늘_0번_남았으면_실패하고_재화가_바뀌지_않는다()
    {
        // 준비: 오늘 3번 다 쓴 기록이다.
        InitializeManager(new Roulette(3, 0, Today));
        SpinRouletteUseCase useCase = CreateUseCase();

        // 실행: 돌린다.
        bool executed = useCase.Execute(out _);

        // 확인: 할 수 없고, 실패하고, 재화와 저장이 그대로다.
        Assert.That(useCase.CanExecute(), Is.False);
        Assert.That(executed, Is.False);
        Assert.That(_added.Count, Is.EqualTo(0));
        Assert.That(_repository.SaveCount, Is.EqualTo(0));
    }

    [Test]
    public void 세_번_돌리면_세_번_더해지고_네_번째는_실패한다()
    {
        // 준비: 기록 없이 초기화한다.
        InitializeManager();
        SpinRouletteUseCase useCase = CreateUseCase();

        // 실행: 네 번 돌린다.
        bool[] results = { useCase.Execute(out _), useCase.Execute(out _), useCase.Execute(out _), useCase.Execute(out _) };

        // 확인: 세 번만 성공하고 세 번만 더해졌다.
        Assert.That(results, Is.EqualTo(new[] { true, true, true, false }));
        Assert.That(_added.Count, Is.EqualTo(3));
        Assert.That(_manager.RemainingToday, Is.EqualTo(0));
    }

    [Test]
    public void 매니저나_재화_더하기가_없으면_만들_수_없다()
    {
        // 실행·확인: 빠진 인자는 예외다.
        Assert.Throws<ArgumentNullException>(() => new SpinRouletteUseCase(null, _ => { }));
        Assert.Throws<ArgumentNullException>(() => new SpinRouletteUseCase(_manager, null));
    }
}
