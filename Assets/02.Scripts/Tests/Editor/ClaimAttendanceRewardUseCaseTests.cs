using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// ClaimAttendanceRewardUseCase가 수령 가능 확인, 수령, 재화 더하기를 순서대로 묶는지 확인하는 테스트.
public class ClaimAttendanceRewardUseCaseTests
{
    private static readonly DateTime Day1 = new DateTime(2026, 12, 1);

    private GameObject _gameObject;
    private AttendanceManager _manager;
    private FakeAttendanceRepository _repository;
    private FakeClock _clock;
    private List<(Currency Currency, int ClaimedCountAtCall)> _added;

    private static DateTime Day(int number) => Day1.AddDays(number - 1);

    private static AttendanceRewards PlanRewards()
    {
        // 기획 테이블: 젬 10 / 젬 20 / 골드 10,000 / 젬 30 / 젬 40 / 골드 20,000 / 젬 50
        return new AttendanceRewards(new List<AttendanceRewardSpec>
        {
            new AttendanceRewardSpec(CurrencyType.Gem, 10),
            new AttendanceRewardSpec(CurrencyType.Gem, 20),
            new AttendanceRewardSpec(CurrencyType.Gold, 10000),
            new AttendanceRewardSpec(CurrencyType.Gem, 30),
            new AttendanceRewardSpec(CurrencyType.Gem, 40),
            new AttendanceRewardSpec(CurrencyType.Gold, 20000),
            new AttendanceRewardSpec(CurrencyType.Gem, 50),
        });
    }

    // 가짜 저장소가 state를 돌려주고 시계가 clockDay일인 상태로 매니저를 초기화한다
    private void InitializeManager(Attendance state, int clockDay)
    {
        _repository = new FakeAttendanceRepository(state);
        _clock = new FakeClock(Day(clockDay));
        _manager.Initialize(PlanRewards(), _repository, _clock);
    }

    // 받은 재화와 그 순간의 받은 칸 수를 쌓는 델리게이트로 유스케이스를 만든다
    private ClaimAttendanceRewardUseCase CreateUseCase()
    {
        return new ClaimAttendanceRewardUseCase(
            _manager,
            currency => _added.Add((currency, _manager.Get().ClaimedCount)));
    }

    [SetUp]
    public void SetUp()
    {
        // EditMode에서는 ExecuteAlways가 없는 MonoBehaviour의 Awake가 불리지 않으므로 씬 없이 컴포넌트만 붙인다
        _gameObject = new GameObject("ClaimAttendanceRewardUseCaseTest");
        _manager = _gameObject.AddComponent<AttendanceManager>();
        _added = new List<(Currency, int)>();
    }

    [TearDown]
    public void TearDown()
    {
        // 테스트가 만든 GameObject를 지운다
        UnityEngine.Object.DestroyImmediate(_gameObject);
    }

    // ---- 정상 ----

    [Test]
    public void 새_사이클에서_1일이면_CanExecute는_true이고_부르기만_해서는_바뀌지_않는다()
    {
        // 준비: 1일에 시작한 새 사이클이고 시계는 1일이다.
        InitializeManager(Attendance.StartCycle(Day(1)), 1);
        ClaimAttendanceRewardUseCase useCase = CreateUseCase();

        // 실행: 확인만 한다.
        bool canExecute = useCase.CanExecute();

        // 확인: true이고 재화는 더해지지 않았으며 받은 칸은 0 그대로다.
        Assert.That(canExecute, Is.True);
        Assert.That(_added.Count, Is.EqualTo(0));
        Assert.That(_manager.Get().ClaimedCount, Is.EqualTo(0));
    }

    [Test]
    public void 새_사이클에서_1일이면_Execute는_true이고_젬_10을_한_번_더한다()
    {
        // 준비: 1일에 시작한 새 사이클이고 시계는 1일이다.
        InitializeManager(Attendance.StartCycle(Day(1)), 1);
        ClaimAttendanceRewardUseCase useCase = CreateUseCase();

        // 실행: 수령한다.
        bool executed = useCase.Execute();

        // 확인: true이고 젬 10이 정확히 한 번 더해졌으며 1칸이다.
        Assert.That(executed, Is.True);
        Assert.That(_added.Count, Is.EqualTo(1));
        Assert.That(_added[0].Currency, Is.EqualTo(new Currency(CurrencyType.Gem, 10)));
        Assert.That(_manager.Get().ClaimedCount, Is.EqualTo(1));
    }

    [Test]
    public void 두_칸을_받은_상태에서_3일에_Execute하면_골드_10000을_한_번_더한다()
    {
        // 준비: 사이클 1일·2칸·마지막 2일이고 시계는 3일이다.
        InitializeManager(new Attendance(Day(1), 2, Day(2)), 3);
        ClaimAttendanceRewardUseCase useCase = CreateUseCase();

        // 실행: 수령한다.
        bool executed = useCase.Execute();

        // 확인: true이고 받은 칸 3의 보상(골드 10,000)이 한 번 더해졌다.
        Assert.That(executed, Is.True);
        Assert.That(_added.Count, Is.EqualTo(1));
        Assert.That(_added[0].Currency, Is.EqualTo(new Currency(CurrencyType.Gold, 10000)));
    }

    [Test]
    public void 재화를_더하는_시점에_받은_칸_수는_이미_1이다()
    {
        // 준비: 1일에 시작한 새 사이클이고 시계는 1일이다.
        InitializeManager(Attendance.StartCycle(Day(1)), 1);
        ClaimAttendanceRewardUseCase useCase = CreateUseCase();

        // 실행: 수령한다.
        useCase.Execute();

        // 확인: 재화를 더하던 순간 받은 칸 수는 이미 1이었다(TryClaim 뒤에 더한다).
        Assert.That(_added.Count, Is.EqualTo(1));
        Assert.That(_added[0].ClaimedCountAtCall, Is.EqualTo(1));
    }

    [Test]
    public void Execute가_성공한_직후_CanExecute는_false다()
    {
        // 준비: 1일에 시작한 새 사이클에서 수령한다.
        InitializeManager(Attendance.StartCycle(Day(1)), 1);
        ClaimAttendanceRewardUseCase useCase = CreateUseCase();
        useCase.Execute();

        // 실행·확인: 곧바로 확인하면 false다.
        Assert.That(useCase.CanExecute(), Is.False);
    }

    // ---- 경계 ----

    [Test]
    public void 여섯_칸을_받은_상태에서_7일에_Execute하면_젬_50을_더하고_더는_받을_수_없다()
    {
        // 준비: 사이클 1일·6칸·마지막 6일이고 시계는 7일이다.
        InitializeManager(new Attendance(Day(1), 6, Day(6)), 7);
        ClaimAttendanceRewardUseCase useCase = CreateUseCase();

        // 실행: 수령한다.
        bool executed = useCase.Execute();

        // 확인: true이고 젬 50이 한 번 더해지며 7칸이고 뒤이은 CanExecute는 false다.
        Assert.That(executed, Is.True);
        Assert.That(_added.Count, Is.EqualTo(1));
        Assert.That(_added[0].Currency, Is.EqualTo(new Currency(CurrencyType.Gem, 50)));
        Assert.That(_manager.Get().ClaimedCount, Is.EqualTo(7));
        Assert.That(useCase.CanExecute(), Is.False);
    }

    [Test]
    public void 날짜가_바뀐_뒤_다시_Execute하면_젬_10_젬_20_순서로_더한다()
    {
        // 준비: 새 사이클에서 1일에 수령한 뒤 시계를 2일로 옮긴다.
        InitializeManager(Attendance.StartCycle(Day(1)), 1);
        ClaimAttendanceRewardUseCase useCase = CreateUseCase();
        bool first = useCase.Execute();
        _clock.UtcNow = Day(2);

        // 실행: 2일에 다시 수령한다.
        bool second = useCase.Execute();

        // 확인: 둘 다 true이고 젬 10, 젬 20 순서로 더해졌다.
        Assert.That(first, Is.True);
        Assert.That(second, Is.True);
        Assert.That(_added.Count, Is.EqualTo(2));
        Assert.That(_added[0].Currency, Is.EqualTo(new Currency(CurrencyType.Gem, 10)));
        Assert.That(_added[1].Currency, Is.EqualTo(new Currency(CurrencyType.Gem, 20)));
    }

    // ---- 예외 ----

    [Test]
    public void 오늘_이미_받았으면_CanExecute는_false다()
    {
        // 준비: 사이클 1일·1칸·마지막 1일이고 시계는 1일(오늘 이미 받음)이다.
        InitializeManager(new Attendance(Day(1), 1, Day(1)), 1);
        ClaimAttendanceRewardUseCase useCase = CreateUseCase();

        // 실행·확인: 수령할 수 없다.
        Assert.That(useCase.CanExecute(), Is.False);
    }

    [Test]
    public void 오늘_이미_받았으면_Execute는_false이고_재화도_저장도_없다()
    {
        // 준비: 사이클 1일·1칸·마지막 1일이고 시계는 1일(오늘 이미 받음)이다.
        InitializeManager(new Attendance(Day(1), 1, Day(1)), 1);
        ClaimAttendanceRewardUseCase useCase = CreateUseCase();

        // 실행: 수령해 본다.
        bool executed = useCase.Execute();

        // 확인: false이고 재화는 더해지지 않았으며 1칸 그대로이고 저장도 없다.
        Assert.That(executed, Is.False);
        Assert.That(_added.Count, Is.EqualTo(0));
        Assert.That(_manager.Get().ClaimedCount, Is.EqualTo(1));
        Assert.That(_repository.SaveCount, Is.EqualTo(0));
    }

    [Test]
    public void 같은_날_Execute를_두_번_부르면_둘째는_false이고_젬_10은_한_번만_더한다()
    {
        // 준비: 1일에 시작한 새 사이클이고 시계는 1일이다.
        InitializeManager(Attendance.StartCycle(Day(1)), 1);
        ClaimAttendanceRewardUseCase useCase = CreateUseCase();

        // 실행: 같은 날 두 번 수령한다.
        bool first = useCase.Execute();
        bool second = useCase.Execute();

        // 확인: 첫째는 true, 둘째는 false이고 젬 10은 한 번만 더해졌다.
        Assert.That(first, Is.True);
        Assert.That(second, Is.False);
        Assert.That(_added.Count, Is.EqualTo(1));
        Assert.That(_added[0].Currency, Is.EqualTo(new Currency(CurrencyType.Gem, 10)));
    }

    [Test]
    public void 사이클이_끝났으면_CanExecute와_Execute가_모두_false이고_재화를_더하지_않는다()
    {
        // 준비: 사이클 1일·6칸·마지막 6일을 시계 7일에 초기화한 뒤 시계를 8일(사이클이 끝남)로 옮긴다.
        InitializeManager(new Attendance(Day(1), 6, Day(6)), 7);
        _clock.UtcNow = Day(8);
        ClaimAttendanceRewardUseCase useCase = CreateUseCase();

        // 실행: 확인하고 수령해 본다.
        bool canExecute = useCase.CanExecute();
        bool executed = useCase.Execute();

        // 확인: 모두 false이고 재화는 더해지지 않았다.
        Assert.That(canExecute, Is.False);
        Assert.That(executed, Is.False);
        Assert.That(_added.Count, Is.EqualTo(0));
    }

    [Test]
    public void 칸을_모두_받았으면_Execute는_false이고_재화를_더하지_않는다()
    {
        // 준비: 사이클 1일·7칸·마지막 7일이고 시계는 7일이다.
        InitializeManager(new Attendance(Day(1), 7, Day(7)), 7);
        ClaimAttendanceRewardUseCase useCase = CreateUseCase();

        // 실행: 수령해 본다.
        bool executed = useCase.Execute();

        // 확인: false이고 재화는 더해지지 않았다.
        Assert.That(executed, Is.False);
        Assert.That(_added.Count, Is.EqualTo(0));
    }

    [Test]
    public void 생성자에_attendance가_null이면_ArgumentNullException을_던진다()
    {
        // 실행·확인: attendance가 null이면 ArgumentNullException이다.
        Assert.Throws<ArgumentNullException>(() => new ClaimAttendanceRewardUseCase(null, _ => { }));
    }

    [Test]
    public void 생성자에_addCurrency가_null이면_ArgumentNullException을_던진다()
    {
        // 실행·확인: addCurrency가 null이면 ArgumentNullException이다.
        Assert.Throws<ArgumentNullException>(() => new ClaimAttendanceRewardUseCase(_manager, null));
    }
}
