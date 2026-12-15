using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// AttendanceManager의 초기화, 오늘 수령, 저장, 변경 알림, 보상 조회를 가짜 시계와 가짜 저장소로 확인하는 테스트.
public class AttendanceManagerTests
{
    private static readonly DateTime Day1 = new DateTime(2026, 12, 1);

    private GameObject _gameObject;
    private AttendanceManager _manager;
    private FakeAttendanceRepository _repository;
    private FakeClock _clock;

    private static DateTime Day(int number) => Day1.AddDays(number - 1);

    // 날짜의 UTC 00:00은 KST 같은 날 09:00이다
    private static FakeClock ClockOn(int number) => new FakeClock(Day(number));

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

    // 가짜 저장소가 state를 돌려주고 시계가 clock인 상태로 매니저를 초기화한다
    private void InitializeManager(Attendance state, FakeClock clock)
    {
        _repository = new FakeAttendanceRepository(state);
        _clock = clock;
        _manager.Initialize(PlanRewards(), _repository, _clock);
    }

    [SetUp]
    public void SetUp()
    {
        // EditMode에서는 ExecuteAlways가 없는 MonoBehaviour의 Awake가 불리지 않으므로 씬 없이 컴포넌트만 붙인다
        _gameObject = new GameObject("AttendanceManagerTest");
        _manager = _gameObject.AddComponent<AttendanceManager>();
    }

    [TearDown]
    public void TearDown()
    {
        // 테스트가 만든 GameObject를 지운다
        UnityEngine.Object.DestroyImmediate(_gameObject);
    }

    // ---- 정상 ----

    [Test]
    public void 시계가_UTC_12월_4일_15시면_저장소_Load에_5일을_넘긴다()
    {
        // 준비: 시계는 UTC 2026-12-04 15:00(KST 12-05 00:00)이다.
        var clock = new FakeClock(new DateTime(2026, 12, 4, 15, 0, 0));

        // 실행: 초기화한다.
        InitializeManager(Attendance.StartCycle(Day(5)), clock);

        // 확인: 저장소 Load는 5일을 받았다.
        Assert.That(_repository.LoadedToday, Is.EqualTo(Day(5)));
    }

    [Test]
    public void 저장소가_3칸_상태를_돌려주면_Get이_같은_값을_돌려준다()
    {
        // 준비: 저장소가 사이클 1일·3칸·마지막 6일을 돌려주고 시계는 7일이다.
        // 실행: 초기화한다.
        InitializeManager(new Attendance(Day(1), 3, Day(6)), ClockOn(7));

        // 확인: Get의 세 값이 저장소가 준 값과 같다.
        IReadOnlyAttendance state = _manager.Get();
        Assert.That(state.CycleStartDate, Is.EqualTo(Day(1)));
        Assert.That(state.ClaimedCount, Is.EqualTo(3));
        Assert.That(state.LastClaimDate, Is.EqualTo(Day(6)));
    }

    [Test]
    public void 새_사이클이고_시계가_시작일이면_CanClaimToday는_true다()
    {
        // 준비: 3일에 시작한 새 사이클이고 시계는 3일이다.
        InitializeManager(Attendance.StartCycle(Day(3)), ClockOn(3));

        // 실행·확인: 오늘 받을 수 있다.
        Assert.That(_manager.CanClaimToday, Is.True);
    }

    [Test]
    public void 새_사이클에서_1일에_TryClaim하면_true이고_상태가_바뀐다()
    {
        // 준비: 1일에 시작한 새 사이클이고 시계는 1일이다.
        InitializeManager(Attendance.StartCycle(Day(1)), ClockOn(1));

        // 실행: 오늘 수령한다.
        bool claimed = _manager.TryClaim();

        // 확인: 성공하고 1칸·마지막 수령일 1일이며 오늘은 더 받을 수 없다.
        Assert.That(claimed, Is.True);
        Assert.That(_manager.Get().ClaimedCount, Is.EqualTo(1));
        Assert.That(_manager.Get().LastClaimDate, Is.EqualTo(Day(1)));
        Assert.That(_manager.CanClaimToday, Is.False);
    }

    [Test]
    public void TryClaim이_성공하면_Save가_한_번_불리고_저장한_값이_맞다()
    {
        // 준비: 1일에 시작한 새 사이클이고 시계는 1일이다.
        InitializeManager(Attendance.StartCycle(Day(1)), ClockOn(1));

        // 실행: 오늘 수령한다.
        _manager.TryClaim();

        // 확인: Save가 한 번 불렸고 저장한 값은 시작 1일·1칸·마지막 1일이다.
        Assert.That(_repository.SaveCount, Is.EqualTo(1));
        Assert.That(_repository.Saved[0].CycleStartDate, Is.EqualTo(Day(1)));
        Assert.That(_repository.Saved[0].ClaimedCount, Is.EqualTo(1));
        Assert.That(_repository.Saved[0].LastClaimDate, Is.EqualTo(Day(1)));
    }

    [Test]
    public void TryClaim이_성공하면_OnAttendanceChanged가_한_번_나간다()
    {
        // 준비: 1일에 시작한 새 사이클이고 이벤트를 받아 적는다.
        InitializeManager(Attendance.StartCycle(Day(1)), ClockOn(1));
        var received = new List<(int ClaimedCount, DateTime? LastClaimDate)>();
        _manager.OnAttendanceChanged += state => received.Add((state.ClaimedCount, state.LastClaimDate));

        // 실행: 오늘 수령한다.
        _manager.TryClaim();

        // 확인: 이벤트가 한 번 나가고 넘어온 상태는 1칸·마지막 1일이다.
        Assert.That(received.Count, Is.EqualTo(1));
        Assert.That(received[0].ClaimedCount, Is.EqualTo(1));
        Assert.That(received[0].LastClaimDate, Is.EqualTo(Day(1)));
    }

    [Test]
    public void 이벤트_핸들러가_불리는_시점에_Save는_이미_한_번_불렸다()
    {
        // 준비: 핸들러가 불리는 순간의 Save 횟수를 적는다.
        InitializeManager(Attendance.StartCycle(Day(1)), ClockOn(1));
        int saveCountInHandler = -1;
        _manager.OnAttendanceChanged += _ => saveCountInHandler = _repository.SaveCount;

        // 실행: 오늘 수령한다.
        _manager.TryClaim();

        // 확인: 알림 때 이미 저장되어 있었다.
        Assert.That(saveCountInHandler, Is.EqualTo(1));
    }

    [Test]
    public void 다음_날로_시계를_옮기면_다시_받을_수_있고_Save는_모두_두_번이다()
    {
        // 준비: 1일에 받은 뒤 시계를 2일로 옮긴다.
        InitializeManager(Attendance.StartCycle(Day(1)), ClockOn(1));
        _manager.TryClaim();
        _clock.UtcNow = Day(2);

        // 실행: 2일에 수령한다.
        bool canClaim = _manager.CanClaimToday;
        bool claimed = _manager.TryClaim();

        // 확인: 받을 수 있고 성공하며 2칸·마지막 2일이고 Save는 두 번 불렸다.
        Assert.That(canClaim, Is.True);
        Assert.That(claimed, Is.True);
        Assert.That(_manager.Get().ClaimedCount, Is.EqualTo(2));
        Assert.That(_manager.Get().LastClaimDate, Is.EqualTo(Day(2)));
        Assert.That(_repository.SaveCount, Is.EqualTo(2));
    }

    [Test]
    public void 기획_테이블로_초기화하면_GetReward가_일차별_보상을_돌려준다()
    {
        // 준비: 기획 테이블로 초기화한다.
        InitializeManager(Attendance.StartCycle(Day(1)), ClockOn(1));

        // 실행·확인: 2일차는 젬 20, 3일차는 골드 10,000이다.
        Assert.That(_manager.GetReward(2), Is.EqualTo(new Currency(CurrencyType.Gem, 20)));
        Assert.That(_manager.GetReward(3), Is.EqualTo(new Currency(CurrencyType.Gold, 10000)));
    }

    [Test]
    public void 끝난_사이클을_10일에_초기화하면_시작_10일_0칸_수령일_null의_새_사이클이고_CanClaimToday는_true다()
    {
        // 준비: 저장소가 사이클 1일·3칸·마지막 6일을 돌려주고 시계는 10일이다.
        // 실행: 초기화한다.
        InitializeManager(new Attendance(Day(1), 3, Day(6)), ClockOn(10));

        // 확인: 시작 10일·0칸·마지막 수령일 null이고 오늘 받을 수 있다.
        IReadOnlyAttendance state = _manager.Get();
        Assert.That(state.CycleStartDate, Is.EqualTo(Day(10)));
        Assert.That(state.ClaimedCount, Is.EqualTo(0));
        Assert.That(state.LastClaimDate, Is.Null);
        Assert.That(_manager.CanClaimToday, Is.True);
    }

    [Test]
    public void 끝난_사이클을_10일에_초기화하면_Save가_한_번_불리고_저장한_값은_새_사이클이다()
    {
        // 준비: 저장소가 사이클 1일·3칸·마지막 6일을 돌려주고 시계는 10일이다.
        // 실행: 초기화한다.
        InitializeManager(new Attendance(Day(1), 3, Day(6)), ClockOn(10));

        // 확인: Save가 한 번 불렸고 저장한 값은 시작 10일·0칸·마지막 수령일 null이다.
        Assert.That(_repository.SaveCount, Is.EqualTo(1));
        Assert.That(_repository.Saved[0].CycleStartDate, Is.EqualTo(Day(10)));
        Assert.That(_repository.Saved[0].ClaimedCount, Is.EqualTo(0));
        Assert.That(_repository.Saved[0].LastClaimDate, Is.Null);
    }

    [Test]
    public void 접속만_한_뒤_12일에_받으면_시작일은_10일이고_16일까지_같은_사이클이다()
    {
        // 준비: 끝난 사이클을 10일에 초기화한다(접속만 하고 받지 않는다).
        InitializeManager(new Attendance(Day(1), 3, Day(6)), ClockOn(10));

        // 실행: 시계를 12일로 옮겨 받는다.
        _clock.UtcNow = Day(12);
        bool claimed = _manager.TryClaim();

        // 확인: 성공하고 시작 10일·1칸·마지막 12일이며 Save는 모두 두 번이다.
        Assert.That(claimed, Is.True);
        Assert.That(_manager.Get().CycleStartDate, Is.EqualTo(Day(10)));
        Assert.That(_manager.Get().ClaimedCount, Is.EqualTo(1));
        Assert.That(_manager.Get().LastClaimDate, Is.EqualTo(Day(12)));
        Assert.That(_repository.SaveCount, Is.EqualTo(2));

        // 확인: 16일에는 같은 사이클이라 받을 수 있고 17일에는 받을 수 없다.
        _clock.UtcNow = Day(16);
        Assert.That(_manager.CanClaimToday, Is.True);
        _clock.UtcNow = Day(17);
        Assert.That(_manager.CanClaimToday, Is.False);
    }

    [Test]
    public void 접속만_하고_저장된_사이클을_같은_날_다시_초기화하면_시작일은_그대로이고_Save는_없다()
    {
        // 준비: 저장소가 시작 10일·0칸·null(접속만 하고 받지 않은 채 저장된 값)을 돌려주고 시계는 10일이다.
        // 실행: 초기화한다.
        InitializeManager(new Attendance(Day(10), 0, null), ClockOn(10));

        // 확인: 시작일은 10일 그대로이고 Save는 불리지 않는다.
        Assert.That(_manager.Get().CycleStartDate, Is.EqualTo(Day(10)));
        Assert.That(_repository.SaveCount, Is.EqualTo(0));
    }

    [Test]
    public void 같은_사이클에서_날짜가_바뀌어_RefreshDate를_부르면_true이고_사이클은_그대로이며_Save_없이_이벤트가_한_번씩_나간다()
    {
        // 준비: 사이클 1일·1칸·마지막 1일을 시계 1일에 초기화하고 이벤트 횟수를 센다.
        InitializeManager(new Attendance(Day(1), 1, Day(1)), ClockOn(1));
        int dayChangedCount = 0;
        int attendanceChangedCount = 0;
        _manager.OnDayChanged += () => dayChangedCount++;
        _manager.OnAttendanceChanged += _ => attendanceChangedCount++;

        // 실행: 시계를 2일(같은 사이클)로 옮기고 부른다.
        _clock.UtcNow = Day(2);
        bool changed = _manager.RefreshDate();

        // 확인: true이고 사이클은 그대로이며 오늘 받을 수 있고 Save는 없고 이벤트는 한 번씩이다.
        Assert.That(changed, Is.True);
        Assert.That(_manager.Get().CycleStartDate, Is.EqualTo(Day(1)));
        Assert.That(_manager.Get().ClaimedCount, Is.EqualTo(1));
        Assert.That(_manager.Get().LastClaimDate, Is.EqualTo(Day(1)));
        Assert.That(_manager.CanClaimToday, Is.True);
        Assert.That(_repository.SaveCount, Is.EqualTo(0));
        Assert.That(dayChangedCount, Is.EqualTo(1));
        Assert.That(attendanceChangedCount, Is.EqualTo(1));
    }

    [Test]
    public void 끝난_사이클이_8일에_새_사이클로_바뀌면_RefreshDate는_true이고_Save_한_번에_새_상태를_알린다()
    {
        // 준비: 사이클 1일·6칸·마지막 6일을 시계 7일에 초기화하고 알림으로 넘어온 상태를 적는다.
        InitializeManager(new Attendance(Day(1), 6, Day(6)), ClockOn(7));
        var received = new List<(DateTime CycleStartDate, int ClaimedCount)>();
        _manager.OnAttendanceChanged += state => received.Add((state.CycleStartDate, state.ClaimedCount));

        // 실행: 시계를 8일(사이클이 끝난 첫날)로 옮기고 부른다.
        _clock.UtcNow = Day(8);
        bool changed = _manager.RefreshDate();

        // 확인: true이고 시작 8일·0칸·null이며 오늘 받을 수 있다.
        Assert.That(changed, Is.True);
        Assert.That(_manager.Get().CycleStartDate, Is.EqualTo(Day(8)));
        Assert.That(_manager.Get().ClaimedCount, Is.EqualTo(0));
        Assert.That(_manager.Get().LastClaimDate, Is.Null);
        Assert.That(_manager.CanClaimToday, Is.True);

        // 확인: Save는 한 번이고 저장한 값은 시작 8일·0칸·null이다.
        Assert.That(_repository.SaveCount, Is.EqualTo(1));
        Assert.That(_repository.Saved[0].CycleStartDate, Is.EqualTo(Day(8)));
        Assert.That(_repository.Saved[0].ClaimedCount, Is.EqualTo(0));
        Assert.That(_repository.Saved[0].LastClaimDate, Is.Null);

        // 확인: OnAttendanceChanged로 넘어온 상태는 시작 8일·0칸이다.
        Assert.That(received.Count, Is.EqualTo(1));
        Assert.That(received[0].CycleStartDate, Is.EqualTo(Day(8)));
        Assert.That(received[0].ClaimedCount, Is.EqualTo(0));
    }

    [Test]
    public void 날짜가_바뀌면_OnDayChanged_다음_OnAttendanceChanged_순서로_나가고_핸들러_시점에_Save는_이미_한_번_불렸다()
    {
        // 준비: 사이클 1일·6칸·마지막 6일을 시계 7일에 초기화하고 이벤트 순서와 핸들러 시점의 Save 횟수를 적는다.
        InitializeManager(new Attendance(Day(1), 6, Day(6)), ClockOn(7));
        var order = new List<string>();
        int saveCountInDayChanged = -1;
        int saveCountInAttendanceChanged = -1;
        _manager.OnDayChanged += () =>
        {
            order.Add("OnDayChanged");
            saveCountInDayChanged = _repository.SaveCount;
        };
        _manager.OnAttendanceChanged += _ =>
        {
            order.Add("OnAttendanceChanged");
            saveCountInAttendanceChanged = _repository.SaveCount;
        };

        // 실행: 시계를 8일로 옮기고 부른다.
        _clock.UtcNow = Day(8);
        _manager.RefreshDate();

        // 확인: OnDayChanged 다음 OnAttendanceChanged 순서이고 두 핸들러 모두 Save가 이미 한 번 불린 뒤다.
        Assert.That(order, Is.EqualTo(new[] { "OnDayChanged", "OnAttendanceChanged" }));
        Assert.That(saveCountInDayChanged, Is.EqualTo(1));
        Assert.That(saveCountInAttendanceChanged, Is.EqualTo(1));
    }

    // ---- 경계 ----

    [Test]
    public void 같은_KST_날이면_RefreshDate는_false이고_Save와_이벤트가_없다()
    {
        // 준비: 사이클 1일·1칸·마지막 1일을 시계 1일(KST 09:00)에 초기화하고 이벤트 횟수를 센다.
        InitializeManager(new Attendance(Day(1), 1, Day(1)), ClockOn(1));
        int dayChangedCount = 0;
        int attendanceChangedCount = 0;
        _manager.OnDayChanged += () => dayChangedCount++;
        _manager.OnAttendanceChanged += _ => attendanceChangedCount++;

        // 실행: 시계를 같은 KST 날의 UTC 12-01 14:59:59.999(KST 23:59:59.999)로 옮기고 부른다.
        _clock.UtcNow = new DateTime(2026, 12, 1, 14, 59, 59, 999);
        bool changed = _manager.RefreshDate();

        // 확인: false이고 Save·이벤트는 한 번도 없으며 상태는 그대로다.
        Assert.That(changed, Is.False);
        Assert.That(_repository.SaveCount, Is.EqualTo(0));
        Assert.That(dayChangedCount, Is.EqualTo(0));
        Assert.That(attendanceChangedCount, Is.EqualTo(0));
        Assert.That(_manager.Get().CycleStartDate, Is.EqualTo(Day(1)));
        Assert.That(_manager.Get().ClaimedCount, Is.EqualTo(1));
        Assert.That(_manager.Get().LastClaimDate, Is.EqualTo(Day(1)));
    }

    [Test]
    public void KST_자정_직전에는_RefreshDate가_false이고_KST_자정에는_true이며_OnDayChanged가_한_번_나간다()
    {
        // 준비: 사이클 1일·1칸·마지막 1일을 UTC 12-01 14:59:59.999(KST 23:59:59.999)에 초기화하고 OnDayChanged 횟수를 센다.
        InitializeManager(new Attendance(Day(1), 1, Day(1)), new FakeClock(new DateTime(2026, 12, 1, 14, 59, 59, 999)));
        int dayChangedCount = 0;
        _manager.OnDayChanged += () => dayChangedCount++;

        // 실행·확인: 바로 부르면 false이고 이벤트는 없다.
        Assert.That(_manager.RefreshDate(), Is.False);
        Assert.That(dayChangedCount, Is.EqualTo(0));

        // 실행: 시계를 UTC 12-01 15:00:00(KST 12-02 00:00)으로 옮기고 부른다.
        _clock.UtcNow = new DateTime(2026, 12, 1, 15, 0, 0);
        bool changed = _manager.RefreshDate();

        // 확인: true이고 OnDayChanged가 한 번 나가며 오늘 받을 수 있다.
        Assert.That(changed, Is.True);
        Assert.That(dayChangedCount, Is.EqualTo(1));
        Assert.That(_manager.CanClaimToday, Is.True);
    }

    [Test]
    public void 날짜가_바뀐_뒤_RefreshDate를_연이어_두_번_불러도_한_번만_반영한다()
    {
        // 준비: 사이클 1일·6칸·마지막 6일을 시계 7일에 초기화하고 이벤트 횟수를 센다.
        InitializeManager(new Attendance(Day(1), 6, Day(6)), ClockOn(7));
        int dayChangedCount = 0;
        int attendanceChangedCount = 0;
        _manager.OnDayChanged += () => dayChangedCount++;
        _manager.OnAttendanceChanged += _ => attendanceChangedCount++;
        _clock.UtcNow = Day(8);

        // 실행: 첫 호출 뒤 Save 횟수를 적고 바로 한 번 더 부른다.
        bool first = _manager.RefreshDate();
        int saveCountAfterFirst = _repository.SaveCount;
        bool second = _manager.RefreshDate();

        // 확인: 첫째는 true, 둘째는 false이고 이벤트는 한 번씩이며 Save 횟수는 첫 호출 뒤와 같다.
        Assert.That(first, Is.True);
        Assert.That(second, Is.False);
        Assert.That(dayChangedCount, Is.EqualTo(1));
        Assert.That(attendanceChangedCount, Is.EqualTo(1));
        Assert.That(_repository.SaveCount, Is.EqualTo(saveCountAfterFirst));
    }

    [Test]
    public void 며칠을_건너뛰어_RefreshDate를_부르면_true이고_OnDayChanged는_한_번이며_새_사이클이_Save_한_번으로_저장된다()
    {
        // 준비: 사이클 1일·3칸·마지막 6일을 시계 2일에 초기화하고 OnDayChanged 횟수를 센다.
        InitializeManager(new Attendance(Day(1), 3, Day(6)), ClockOn(2));
        int dayChangedCount = 0;
        _manager.OnDayChanged += () => dayChangedCount++;

        // 실행: 시계를 10일로 한 번에 옮기고 부른다.
        _clock.UtcNow = Day(10);
        bool changed = _manager.RefreshDate();

        // 확인: true이고 OnDayChanged는 한 번이며 시작 10일·0칸이고 Save는 한 번이다.
        Assert.That(changed, Is.True);
        Assert.That(dayChangedCount, Is.EqualTo(1));
        Assert.That(_manager.Get().CycleStartDate, Is.EqualTo(Day(10)));
        Assert.That(_manager.Get().ClaimedCount, Is.EqualTo(0));
        Assert.That(_repository.SaveCount, Is.EqualTo(1));
    }

    [Test]
    public void 사이클_마지막_날인_7일로_RefreshDate하면_true이고_사이클을_유지하며_Save_없이_받을_수_있다()
    {
        // 준비: 사이클 1일·3칸·마지막 6일을 시계 6일에 초기화한다.
        InitializeManager(new Attendance(Day(1), 3, Day(6)), ClockOn(6));

        // 실행: 시계를 7일(사이클 마지막 날)로 옮기고 부른다.
        _clock.UtcNow = Day(7);
        bool changed = _manager.RefreshDate();

        // 확인: true이고 시작 1일·3칸·마지막 6일 그대로이며 Save는 없고 오늘 받을 수 있다.
        Assert.That(changed, Is.True);
        Assert.That(_manager.Get().CycleStartDate, Is.EqualTo(Day(1)));
        Assert.That(_manager.Get().ClaimedCount, Is.EqualTo(3));
        Assert.That(_manager.Get().LastClaimDate, Is.EqualTo(Day(6)));
        Assert.That(_repository.SaveCount, Is.EqualTo(0));
        Assert.That(_manager.CanClaimToday, Is.True);
    }

    [Test]
    public void 칸을_모두_받은_뒤_8일로_RefreshDate하면_새_사이클이_되고_받을_수_있으며_Save는_한_번이다()
    {
        // 준비: 사이클 1일·7칸·마지막 7일을 시계 7일에 초기화한다(칸을 모두 받아 오늘 받을 수 없다).
        InitializeManager(new Attendance(Day(1), 7, Day(7)), ClockOn(7));
        Assert.That(_manager.CanClaimToday, Is.False);

        // 실행: 시계를 8일로 옮기고 부른다.
        _clock.UtcNow = Day(8);
        bool changed = _manager.RefreshDate();

        // 확인: true이고 시작 8일·0칸이며 오늘 받을 수 있고 Save는 한 번이다.
        Assert.That(changed, Is.True);
        Assert.That(_manager.Get().CycleStartDate, Is.EqualTo(Day(8)));
        Assert.That(_manager.Get().ClaimedCount, Is.EqualTo(0));
        Assert.That(_manager.CanClaimToday, Is.True);
        Assert.That(_repository.SaveCount, Is.EqualTo(1));
    }

    [Test]
    public void 사이클_마지막_날인_7일에_초기화하면_사이클을_유지하고_Save는_없다()
    {
        // 준비: 저장소가 사이클 1일·3칸·마지막 6일을 돌려주고 시계는 7일(사이클 마지막 날)이다.
        // 실행: 초기화한다.
        InitializeManager(new Attendance(Day(1), 3, Day(6)), ClockOn(7));

        // 확인: 시작 1일·3칸·마지막 6일 그대로이고 Save는 불리지 않는다.
        IReadOnlyAttendance state = _manager.Get();
        Assert.That(state.CycleStartDate, Is.EqualTo(Day(1)));
        Assert.That(state.ClaimedCount, Is.EqualTo(3));
        Assert.That(state.LastClaimDate, Is.EqualTo(Day(6)));
        Assert.That(_repository.SaveCount, Is.EqualTo(0));
    }

    [Test]
    public void 사이클이_끝난_첫날인_8일에_초기화하면_새_사이클이_되고_Save는_한_번이다()
    {
        // 준비: 저장소가 사이클 1일·3칸·마지막 6일을 돌려주고 시계는 8일(사이클이 끝난 첫날)이다.
        // 실행: 초기화한다.
        InitializeManager(new Attendance(Day(1), 3, Day(6)), ClockOn(8));

        // 확인: 시작 8일·0칸·마지막 수령일 null이고 Save는 한 번 불린다.
        IReadOnlyAttendance state = _manager.Get();
        Assert.That(state.CycleStartDate, Is.EqualTo(Day(8)));
        Assert.That(state.ClaimedCount, Is.EqualTo(0));
        Assert.That(state.LastClaimDate, Is.Null);
        Assert.That(_repository.SaveCount, Is.EqualTo(1));
    }

    [Test]
    public void 칸을_모두_받고_8일에_초기화하면_새_사이클이_되고_받을_수_있으며_Save는_한_번이다()
    {
        // 준비: 사이클 1일에 1~7일 매일 받아 7칸·마지막 7일이고 시계는 8일이다.
        // 실행: 초기화한다.
        InitializeManager(new Attendance(Day(1), 7, Day(7)), ClockOn(8));

        // 확인: 시작 8일·0칸이고 오늘 받을 수 있으며 Save는 한 번 불린다.
        Assert.That(_manager.Get().CycleStartDate, Is.EqualTo(Day(8)));
        Assert.That(_manager.Get().ClaimedCount, Is.EqualTo(0));
        Assert.That(_manager.CanClaimToday, Is.True);
        Assert.That(_repository.SaveCount, Is.EqualTo(1));
    }

    [Test]
    public void KST_7일_23시_59분에는_사이클을_유지하고_KST_8일_0시에는_새_사이클이_된다()
    {
        // 준비·실행: 시작 1일 사이클을 UTC 12-07 14:59(KST 7일 23:59)에 초기화한다.
        InitializeManager(new Attendance(Day(1), 3, Day(6)), new FakeClock(new DateTime(2026, 12, 7, 14, 59, 0)));

        // 확인: 사이클을 유지하고 Save는 불리지 않는다.
        Assert.That(_manager.Get().CycleStartDate, Is.EqualTo(Day(1)));
        Assert.That(_repository.SaveCount, Is.EqualTo(0));

        // 준비·실행: 같은 상태를 UTC 12-07 15:00(KST 8일 00:00)에 초기화한다.
        InitializeManager(new Attendance(Day(1), 3, Day(6)), new FakeClock(new DateTime(2026, 12, 7, 15, 0, 0)));

        // 확인: 시작 8일·0칸의 새 사이클이 되고 Save는 한 번 불린다.
        Assert.That(_manager.Get().CycleStartDate, Is.EqualTo(Day(8)));
        Assert.That(_manager.Get().ClaimedCount, Is.EqualTo(0));
        Assert.That(_repository.SaveCount, Is.EqualTo(1));
    }

    [Test]
    public void KST_자정_직전에_받은_뒤_같은_시각에는_CanClaimToday와_TryClaim이_false다()
    {
        // 준비: 5일에 시작한 새 사이클이고 시계는 UTC 12-05 14:59:59.999(KST 12-05 23:59:59.999)이다.
        InitializeManager(Attendance.StartCycle(Day(5)), new FakeClock(new DateTime(2026, 12, 5, 14, 59, 59, 999)));
        bool firstClaimed = _manager.TryClaim();

        // 실행: 같은 시각에 다시 확인하고 받아 본다.
        bool canClaim = _manager.CanClaimToday;
        bool secondClaimed = _manager.TryClaim();

        // 확인: 처음은 성공하고 이후는 모두 false다.
        Assert.That(firstClaimed, Is.True);
        Assert.That(canClaim, Is.False);
        Assert.That(secondClaimed, Is.False);
    }

    [Test]
    public void KST_자정이_지나면_CanClaimToday가_true이고_TryClaim이_성공한다()
    {
        // 준비: 위 상태에서 받은 뒤 시계를 UTC 12-05 15:00:00(KST 12-06 00:00)으로 옮긴다.
        InitializeManager(Attendance.StartCycle(Day(5)), new FakeClock(new DateTime(2026, 12, 5, 14, 59, 59, 999)));
        _manager.TryClaim();
        _clock.UtcNow = new DateTime(2026, 12, 5, 15, 0, 0);

        // 실행: 확인하고 받는다.
        bool canClaim = _manager.CanClaimToday;
        bool claimed = _manager.TryClaim();

        // 확인: 받을 수 있고 성공하며 마지막 수령일은 6일이다.
        Assert.That(canClaim, Is.True);
        Assert.That(claimed, Is.True);
        Assert.That(_manager.Get().LastClaimDate, Is.EqualTo(Day(6)));
    }

    [Test]
    public void 사이클_마지막_날에는_CanClaimToday가_true이고_TryClaim으로_7칸이_된다()
    {
        // 준비: 사이클 1일·6칸·마지막 6일이고 시계는 7일(사이클 마지막 날)이다.
        InitializeManager(new Attendance(Day(1), 6, Day(6)), ClockOn(7));

        // 실행: 확인하고 받는다.
        bool canClaim = _manager.CanClaimToday;
        bool claimed = _manager.TryClaim();

        // 확인: 받을 수 있고 성공하며 7칸이다.
        Assert.That(canClaim, Is.True);
        Assert.That(claimed, Is.True);
        Assert.That(_manager.Get().ClaimedCount, Is.EqualTo(7));
    }

    [Test]
    public void 사이클이_끝난_첫날에는_받을_수_없고_저장도_알림도_없다()
    {
        // 준비: 사이클 1일·6칸·마지막 6일을 시계 7일에 초기화한 뒤 시계를 8일(사이클이 끝난 첫날)로 옮긴다.
        InitializeManager(new Attendance(Day(1), 6, Day(6)), ClockOn(7));
        _clock.UtcNow = Day(8);
        int changedCount = 0;
        _manager.OnAttendanceChanged += _ => changedCount++;

        // 실행: 확인하고 받아 본다.
        bool canClaim = _manager.CanClaimToday;
        bool claimed = _manager.TryClaim();

        // 확인: 모두 false이고 저장·알림은 없으며 6칸 그대로다.
        Assert.That(canClaim, Is.False);
        Assert.That(claimed, Is.False);
        Assert.That(_repository.SaveCount, Is.EqualTo(0));
        Assert.That(changedCount, Is.EqualTo(0));
        Assert.That(_manager.Get().ClaimedCount, Is.EqualTo(6));
    }

    [Test]
    public void 칸을_모두_받았으면_CanClaimToday는_false다()
    {
        // 준비: 사이클 1일·7칸·마지막 7일이고 시계는 7일이다.
        InitializeManager(new Attendance(Day(1), 7, Day(7)), ClockOn(7));

        // 실행·확인: 오늘 받을 수 없다.
        Assert.That(_manager.CanClaimToday, Is.False);
    }

    // ---- 예외 ----

    [Test]
    public void Initialize_전에_RefreshDate를_부르면_예외_없이_false이고_이벤트는_나가지_않는다()
    {
        // 준비: Initialize를 부르지 않은 매니저에 이벤트를 구독한다.
        int dayChangedCount = 0;
        int attendanceChangedCount = 0;
        _manager.OnDayChanged += () => dayChangedCount++;
        _manager.OnAttendanceChanged += _ => attendanceChangedCount++;

        // 실행: 부른다.
        bool changed = true;
        Assert.DoesNotThrow(() => changed = _manager.RefreshDate());

        // 확인: false이고 이벤트는 나가지 않는다.
        Assert.That(changed, Is.False);
        Assert.That(dayChangedCount, Is.EqualTo(0));
        Assert.That(attendanceChangedCount, Is.EqualTo(0));
    }

    [Test]
    public void 구독자가_없어도_날짜가_바뀌어_RefreshDate를_부르면_예외_없이_true다()
    {
        // 준비: 사이클 1일·1칸·마지막 1일을 시계 1일에 초기화하고 이벤트는 구독하지 않는다. 시계를 2일로 옮긴다.
        InitializeManager(new Attendance(Day(1), 1, Day(1)), ClockOn(1));
        _clock.UtcNow = Day(2);

        // 실행·확인: 예외 없이 true를 돌려준다.
        bool changed = false;
        Assert.DoesNotThrow(() => changed = _manager.RefreshDate());
        Assert.That(changed, Is.True);
    }

    [Test]
    public void 오늘_이미_받았으면_TryClaim은_false이고_저장도_알림도_없다()
    {
        // 준비: 사이클 1일·1칸·마지막 1일이고 시계는 1일(오늘 이미 받음)이다.
        InitializeManager(new Attendance(Day(1), 1, Day(1)), ClockOn(1));
        int changedCount = 0;
        _manager.OnAttendanceChanged += _ => changedCount++;

        // 실행: 받아 본다.
        bool claimed = _manager.TryClaim();

        // 확인: false이고 1칸 그대로이며 저장·알림은 한 번도 없다.
        Assert.That(claimed, Is.False);
        Assert.That(_manager.Get().ClaimedCount, Is.EqualTo(1));
        Assert.That(_repository.SaveCount, Is.EqualTo(0));
        Assert.That(changedCount, Is.EqualTo(0));
    }

    [Test]
    public void 같은_날_TryClaim을_두_번_부르면_둘째는_false이고_Save와_알림은_한_번이다()
    {
        // 준비: 새 사이클이고 이벤트 횟수를 센다.
        InitializeManager(Attendance.StartCycle(Day(1)), ClockOn(1));
        int changedCount = 0;
        _manager.OnAttendanceChanged += _ => changedCount++;

        // 실행: 같은 날 두 번 받는다.
        bool first = _manager.TryClaim();
        bool second = _manager.TryClaim();

        // 확인: 첫째는 true, 둘째는 false이고 Save·알림은 한 번, 1칸이다.
        Assert.That(first, Is.True);
        Assert.That(second, Is.False);
        Assert.That(_repository.SaveCount, Is.EqualTo(1));
        Assert.That(changedCount, Is.EqualTo(1));
        Assert.That(_manager.Get().ClaimedCount, Is.EqualTo(1));
    }

    [Test]
    public void 끝난_사이클이_새_사이클로_바뀌어도_Initialize는_OnAttendanceChanged를_내지_않는다()
    {
        // 준비: Initialize 전에 이벤트를 구독해 호출 횟수를 센다.
        int changedCount = 0;
        _manager.OnAttendanceChanged += _ => changedCount++;

        // 실행: 사이클 1일·6칸·마지막 6일을 시계 8일에 초기화한다(새 사이클로 바뀐다).
        InitializeManager(new Attendance(Day(1), 6, Day(6)), ClockOn(8));

        // 확인: 호출 횟수는 0이다.
        Assert.That(changedCount, Is.EqualTo(0));
    }

    [Test]
    public void Initialize에_rewards가_null이면_ArgumentNullException을_던진다()
    {
        // 준비: 정상 저장소와 시계를 만든다.
        var repository = new FakeAttendanceRepository(Attendance.StartCycle(Day(1)));

        // 실행·확인: rewards가 null이면 ArgumentNullException이다.
        Assert.Throws<ArgumentNullException>(() => _manager.Initialize(null, repository, ClockOn(1)));
    }

    [Test]
    public void Initialize에_repository가_null이면_ArgumentNullException을_던진다()
    {
        // 실행·확인: repository가 null이면 ArgumentNullException이다.
        Assert.Throws<ArgumentNullException>(() => _manager.Initialize(PlanRewards(), null, ClockOn(1)));
    }

    [Test]
    public void Initialize에_clock이_null이면_ArgumentNullException을_던진다()
    {
        // 준비: 정상 저장소를 만든다.
        var repository = new FakeAttendanceRepository(Attendance.StartCycle(Day(1)));

        // 실행·확인: clock이 null이면 ArgumentNullException이다.
        Assert.Throws<ArgumentNullException>(() => _manager.Initialize(PlanRewards(), repository, null));
    }

    // ---- 서버 보상 테이블 ----

    // 7일차만 젬 100인 서버 보상 목록
    private static List<AttendanceRewardSpec> ServerSpecs()
    {
        return new List<AttendanceRewardSpec>
        {
            new AttendanceRewardSpec(CurrencyType.Gem, 10),
            new AttendanceRewardSpec(CurrencyType.Gem, 20),
            new AttendanceRewardSpec(CurrencyType.Gold, 10000),
            new AttendanceRewardSpec(CurrencyType.Gem, 30),
            new AttendanceRewardSpec(CurrencyType.Gem, 40),
            new AttendanceRewardSpec(CurrencyType.Gold, 20000),
            new AttendanceRewardSpec(CurrencyType.Gem, 100),
        };
    }

    [Test]
    public void TryApplyRewards에_올바른_7줄을_주면_true고_GetReward가_서버_값을_돌려준다()
    {
        // 준비: 기획 테이블(7일차 젬 50)로 초기화한다.
        InitializeManager(Attendance.StartCycle(Day(1)), ClockOn(1));

        // 실행: 서버 목록을 적용한다.
        bool applied = _manager.TryApplyRewards(ServerSpecs());

        // 확인: 적용되었고 7일차는 젬 100이다.
        Assert.That(applied, Is.True);
        Assert.That(_manager.GetReward(7), Is.EqualTo(new Currency(CurrencyType.Gem, 100)));
    }

    [Test]
    public void TryApplyRewards에_올바른_7줄을_주면_OnRewardsChanged를_한_번_낸다()
    {
        // 준비: 초기화하고 알림 횟수를 센다.
        InitializeManager(Attendance.StartCycle(Day(1)), ClockOn(1));
        int changedCount = 0;
        _manager.OnRewardsChanged += () => changedCount++;

        // 실행: 서버 목록을 적용한다.
        _manager.TryApplyRewards(ServerSpecs());

        // 확인: 한 번 알렸다.
        Assert.That(changedCount, Is.EqualTo(1));
    }

    [Test]
    public void TryApplyRewards에_null을_주면_false고_기획_값과_알림이_그대로다()
    {
        // 준비: 초기화하고 알림 횟수를 센다.
        InitializeManager(Attendance.StartCycle(Day(1)), ClockOn(1));
        int changedCount = 0;
        _manager.OnRewardsChanged += () => changedCount++;

        // 실행: 서버에서 받지 못한 경우(null)를 적용한다.
        bool applied = _manager.TryApplyRewards(null);

        // 확인: 적용되지 않았고 7일차는 기획 값 젬 50이며 알리지 않았다.
        Assert.That(applied, Is.False);
        Assert.That(_manager.GetReward(7), Is.EqualTo(new Currency(CurrencyType.Gem, 50)));
        Assert.That(changedCount, Is.EqualTo(0));
    }

    [Test]
    public void TryApplyRewards에_6줄을_주면_false고_기획_값과_알림이_그대로다()
    {
        // 준비: 초기화하고 알림 횟수를 센다. 서버 목록에서 7일차를 뺀다.
        InitializeManager(Attendance.StartCycle(Day(1)), ClockOn(1));
        int changedCount = 0;
        _manager.OnRewardsChanged += () => changedCount++;
        List<AttendanceRewardSpec> specs = ServerSpecs();
        specs.RemoveAt(6);

        // 실행: 6줄을 적용한다.
        bool applied = _manager.TryApplyRewards(specs);

        // 확인: 적용되지 않았고 기획 값이 그대로이며 알리지 않았다.
        Assert.That(applied, Is.False);
        Assert.That(_manager.GetReward(7), Is.EqualTo(new Currency(CurrencyType.Gem, 50)));
        Assert.That(changedCount, Is.EqualTo(0));
    }

    [Test]
    public void TryApplyRewards에_Ruby_줄이_있으면_false고_기획_값이_그대로다()
    {
        // 준비: 초기화하고 서버 목록의 4일차를 Ruby로 바꾼다.
        InitializeManager(Attendance.StartCycle(Day(1)), ClockOn(1));
        List<AttendanceRewardSpec> specs = ServerSpecs();
        specs[3] = new AttendanceRewardSpec(CurrencyType.Ruby, 30);

        // 실행: 적용한다.
        bool applied = _manager.TryApplyRewards(specs);

        // 확인: 적용되지 않았고 4일차는 기획 값 젬 30이다.
        Assert.That(applied, Is.False);
        Assert.That(_manager.GetReward(4), Is.EqualTo(new Currency(CurrencyType.Gem, 30)));
    }
}
