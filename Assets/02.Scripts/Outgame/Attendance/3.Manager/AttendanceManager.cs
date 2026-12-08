using System;
using UnityEngine;
using UnityEngine.SceneManagement;

// 출석 보상 테이블을 검사해 일차별 보상을 내놓고, 출석 상태를 들고 오늘 수령과 저장, 변경 알림을 맡는 매니저.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    private const string LoginSceneName = "LoginScene";

    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    private AttendanceRewards _rewards;
    private Attendance _attendance;
    private IAttendanceRepository _repository;
    private IClock _clock;

    // 출석 상태가 바뀌면 바뀐 상태를 알린다
    public event Action<IReadOnlyAttendance> OnAttendanceChanged;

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

    public void Initialize(AttendanceRewards rewards, IAttendanceRepository repository, IClock clock)
    {
        // 빠진 인자는 받을 수 없다
        _rewards = rewards ?? throw new ArgumentNullException(nameof(rewards));
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _clock = clock ?? throw new ArgumentNullException(nameof(clock));

        // 오늘 KST 날짜로 저장된 출석 상태를 불러온다
        _attendance = _repository.Load(Today);

        // 끝난 사이클이면 오늘 시작하는 새 사이클로 바꾸고, 바뀌었을 때만 저장한다(알리지 않는다)
        if (_attendance.TryStartNewCycle(Today))
        {
            _repository.Save(_attendance);
        }
    }

    public Currency GetReward(int day)
    {
        // 일차별 보상을 보상 목록에서 꺼낸다
        return _rewards.GetReward(day);
    }

    public IReadOnlyAttendance Get()
    {
        // 읽기 전용으로 출석 상태를 내보낸다
        return _attendance;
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
