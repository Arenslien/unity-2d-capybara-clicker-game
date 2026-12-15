using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// 출석 보상 테이블(서버 값, 못 받으면 SO 값)을 검사해 일차별 보상을 내놓고, 출석 상태를 들고 오늘 수령과 저장, 변경 알림을 맡는 매니저.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    private const string LoginSceneName = "LoginScene";

    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    private AttendanceRewards _rewards;
    private Attendance _attendance;
    private IAttendanceRepository _repository;
    private IClock _clock;
    private DateTime _currentDate;
    private Coroutine _midnightTimer;

    // 출석 상태가 바뀌면 바뀐 상태를 알린다
    public event Action<IReadOnlyAttendance> OnAttendanceChanged;

    // 날짜가 바뀐 것을 알린다(RefreshDate가 날짜 변경을 처리한 뒤 한 번 낸다)
    public event Action OnDayChanged;

    // 보상 목록이 서버 값으로 바뀐 것을 알린다
    public event Action OnRewardsChanged;

    // 지금 시계의 KST 날짜로 오늘 받을 수 있는지 돌려준다
    public bool CanClaimToday => _attendance.CanClaim(Today);

    // 지금 시계의 KST 날짜
    private DateTime Today => KstCalendar.ToDate(_clock.UtcNow);

    protected override void Awake()
    {
        base.Awake();

        // 테이블이 연결되지 않았으면 시작할 수 없다
        if (_rewardTable == null)
        {
            throw new InvalidOperationException($"{nameof(AttendanceManager)}에 {nameof(AttendanceRewardTableSO)}가 연결되지 않았습니다.");
        }

        // 테이블을 검사해 보상 목록을 만든다(틀리면 AttendanceRewards가 이유를 담아 예외를 던진다)
        _rewards = new AttendanceRewards(_rewardTable.Rewards);

        // 로그인한 이메일이 없으면 오늘 시작하는 빈 사이클만 채우고 로그인 씬을 연다
        AccountManager accountManager = AccountManager.Instance;
        if (accountManager == null || !accountManager.IsSignedIn)
        {
            Debug.LogWarning($"{nameof(AttendanceManager)}: 로그인한 이메일이 없어 {LoginSceneName}을 엽니다.");
            _clock = new SystemClock();
            _attendance = Attendance.StartCycle(Today);
            SceneManager.LoadScene(LoginSceneName);
            return;
        }

        // 로그인한 이메일로 저장소와 시계를 만들어 초기화한다
        Initialize(_rewards, new PlayerPrefsAttendanceRepository(accountManager.Email), new SystemClock());
    }

    private void Start()
    {
        // 서버에서 보상 테이블을 받아 오기 시작한다(기다리는 동안은 SO 값을 쓴다)
        LoadServerRewards();

        // 초기화된 뒤에만 다음 KST 자정 타이머를 건다
        if (_repository == null) return;
        RestartMidnightTimer();
    }

    // 서버 보상 테이블을 받아 쓸 수 있으면 바꾸고, 아니면 SO 값을 그대로 둔다
    private async void LoadServerRewards()
    {
        // 서버에서 보상 목록을 받는다
        IAttendanceRewardTableSource source = new ServerAttendanceRewardTableSource();
        IReadOnlyList<AttendanceRewardSpec> specs = await source.Load();

        // 기다리는 사이 매니저가 사라졌으면 아무것도 하지 않는다
        if (this == null) return;

        // 받은 목록을 쓸 수 없으면 SO 값을 그대로 쓴다
        if (!TryApplyRewards(specs))
        {
            Debug.LogWarning($"{nameof(AttendanceManager)}: 서버 출석 보상 테이블을 쓸 수 없어 {nameof(AttendanceRewardTableSO)} 값을 씁니다.");
        }
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        // 앱으로 돌아왔을 때만 날짜를 다시 확인한다
        if (hasFocus) RefreshAndRestartTimer();
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        // 일시정지가 풀렸을 때만 날짜를 다시 확인한다
        if (!pauseStatus) RefreshAndRestartTimer();
    }

    // 날짜를 다시 확인하고, 날짜가 바뀌었으면 자정 타이머를 다시 건다
    private void RefreshAndRestartTimer()
    {
        // 날짜가 바뀐 경우에만 타이머를 다시 건다
        if (RefreshDate())
        {
            RestartMidnightTimer();
        }
    }

    // 돌고 있는 자정 타이머를 멈추고 새로 시작한다
    private void RestartMidnightTimer()
    {
        // 돌고 있는 타이머가 있으면 멈춘다
        if (_midnightTimer != null)
        {
            StopCoroutine(_midnightTimer);
        }

        // 지금 시각 기준으로 다음 자정 타이머를 새로 시작한다
        _midnightTimer = StartCoroutine(WaitForNextMidnight());
    }

    // 다음 KST 자정까지 기다렸다가 날짜를 다시 확인하는 일을 되풀이한다
    private IEnumerator WaitForNextMidnight()
    {
        while (true)
        {
            // 다음 자정까지 실제 시간으로 기다린 뒤 날짜를 확인한다
            yield return new WaitForSecondsRealtime((float)KstCalendar.UntilNextMidnight(_clock.UtcNow).TotalSeconds);
            RefreshDate();
        }
    }

    public void Initialize(AttendanceRewards rewards, IAttendanceRepository repository, IClock clock)
    {
        // 빠진 인자는 받을 수 없다
        _rewards = rewards ?? throw new ArgumentNullException(nameof(rewards));
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _clock = clock ?? throw new ArgumentNullException(nameof(clock));

        // 지금 알고 있는 날짜를 오늘 KST 날짜로 채우고, 그 날짜로 저장된 출석 상태를 불러온다
        DateTime today = Today;
        _currentDate = today;
        _attendance = _repository.Load(today);

        // 끝난 사이클이면 오늘 시작하는 새 사이클로 바꾸고, 바뀌었을 때만 저장한다(알리지 않는다)
        if (_attendance.TryStartNewCycle(today))
        {
            _repository.Save(_attendance);
        }
    }

    public Currency GetReward(int day)
    {
        // 일차별 보상을 보상 목록에서 꺼낸다
        return _rewards.GetReward(day);
    }

    public bool TryApplyRewards(IReadOnlyList<AttendanceRewardSpec> specs)
    {
        // 받은 목록이 없으면 지금 보상을 그대로 둔다
        if (specs == null) return false;

        // 검사를 통과하지 못하면 지금 보상을 그대로 둔다
        AttendanceRewards rewards;
        try
        {
            rewards = new AttendanceRewards(specs);
        }
        catch (ArgumentException)
        {
            return false;
        }

        // 통과한 목록으로 바꾸고 알린다
        _rewards = rewards;
        OnRewardsChanged?.Invoke();
        return true;
    }

    public IReadOnlyAttendance Get()
    {
        // 읽기 전용으로 출석 상태를 내보낸다
        return _attendance;
    }

    public bool RefreshDate()
    {
        // 초기화 전이면 저장소가 없으므로 아무것도 하지 않는다
        if (_repository == null) return false;

        // 날짜가 그대로면 아무것도 하지 않는다
        DateTime today = Today;
        if (today == _currentDate) return false;

        // 날짜가 바뀌었으면 새 날짜를 기억하고, 끝난 사이클이면 새로 시작해 바뀌었을 때만 저장한다
        _currentDate = today;
        if (_attendance.TryStartNewCycle(today))
        {
            _repository.Save(_attendance);
        }

        // 저장한 뒤 날짜 변경과 출석 상태 변경을 차례로 알린다
        OnDayChanged?.Invoke();
        OnAttendanceChanged?.Invoke(_attendance);
        return true;
    }

    public bool TryClaim()
    {
        // 오늘 받지 못하면 저장도 알림도 하지 않는다
        if (!_attendance.TryClaim(Today)) return false;

        // 받은 상태를 저장하고 알린다
        _repository.Save(_attendance);
        OnAttendanceChanged?.Invoke(_attendance);
        return true;
    }
}
