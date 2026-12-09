using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// 룰렛 기획 값을 검사해(잘못된 값은 기본값으로 바꾸고 에러 로그) 칸을 내놓고, 룰렛 상태를 들고 돌리기 기록과 저장, 날짜 변경 감지, 변경 알림을 맡는 매니저.
public class RouletteManager : SingletonBehaviour<RouletteManager>
{
    private const string LoginSceneName = "LoginScene";

    [SerializeField] private RouletteTableSO _table;

    private readonly List<RouletteSlotSpec> _slots = new List<RouletteSlotSpec>();
    private readonly List<int> _weights = new List<int>();
    private int _totalWeight;
    private Roulette _roulette;
    private IRouletteRepository _repository;
    private IClock _clock;
    private DateTime _currentDate;
    private Coroutine _midnightTimer;

    // 룰렛 상태가 바뀌면 바뀐 상태를 알린다
    public event Action<IReadOnlyRoulette> OnRouletteChanged;

    // 날짜가 바뀐 것을 알린다(RefreshDate가 날짜 변경을 처리한 뒤 한 번 낸다)
    public event Action OnDayChanged;

    // 검사를 마친 6칸
    public IReadOnlyList<RouletteSlotSpec> Slots => _slots;

    public int DailySpins { get; private set; } = RouletteDraw.DefaultDailySpins;

    public float SpinDurationSeconds { get; private set; } = RouletteDraw.DefaultSpinDurationSeconds;

    // 지금 시계의 KST 날짜로 오늘 남은 횟수를 돌려준다
    public int RemainingToday => _roulette.GetRemaining(Today);

    // 지금 시계의 KST 날짜로 오늘 돌릴 수 있는지 돌려준다(초기화 전이면 돌릴 수 없다)
    public bool CanSpinToday => _repository != null && _roulette.CanSpin(Today);

    // 지금 시계의 KST 날짜
    private DateTime Today => KstCalendar.ToDate(_clock.UtcNow);

    protected override void Awake()
    {
        base.Awake();

        // 테이블이 없으면 에러 로그를 남기고 모든 값을 기본값으로 쓴다
        if (_table == null)
        {
            Debug.LogError($"{nameof(RouletteManager)}에 {nameof(RouletteTableSO)}가 연결되지 않아 기본값으로 진행합니다.");
        }
        IReadOnlyList<RouletteSlotSpec> slots = _table != null ? _table.Slots : new List<RouletteSlotSpec>();
        int dailySpins = _table != null ? _table.DailySpins : RouletteDraw.DefaultDailySpins;
        float spinDuration = _table != null ? _table.SpinDurationSeconds : RouletteDraw.DefaultSpinDurationSeconds;

        // 로그인한 이메일이 없으면 기획 값과 빈 기록만 채우고 로그인 씬을 연다
        AccountManager accountManager = AccountManager.Instance;
        if (accountManager == null || !accountManager.IsSignedIn)
        {
            Debug.LogWarning($"{nameof(RouletteManager)}: 로그인한 이메일이 없어 {LoginSceneName}을 엽니다.");
            ApplySpec(slots, dailySpins, spinDuration);
            _clock = new SystemClock();
            _roulette = Roulette.CreateEmpty(DailySpins);
            SceneManager.LoadScene(LoginSceneName);
            return;
        }

        // 로그인한 이메일로 저장소와 시계를 만들어 초기화한다
        Initialize(slots, dailySpins, spinDuration, new PlayerPrefsRouletteRepository(accountManager.Email), new SystemClock());
    }

    private void Start()
    {
        // 초기화된 뒤에만 다음 KST 자정 타이머를 건다
        if (_repository == null) return;
        RestartMidnightTimer();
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
        if (RefreshDate())
        {
            RestartMidnightTimer();
        }
    }

    // 돌고 있는 자정 타이머를 멈추고 새로 시작한다
    private void RestartMidnightTimer()
    {
        // 돌고 있는 타이머가 있으면 멈추고, 지금 시각 기준으로 다음 자정 타이머를 새로 시작한다
        if (_midnightTimer != null)
        {
            StopCoroutine(_midnightTimer);
        }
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

    public bool RefreshDate()
    {
        // 초기화 전이면 저장소가 없으므로 아무것도 하지 않는다
        if (_repository == null) return false;

        // 날짜가 그대로면 아무것도 하지 않는다
        DateTime today = Today;
        if (today == _currentDate) return false;

        // 새 날짜를 기억한다(오늘 남은 횟수는 엔티티가 날짜 비교로 정하므로 저장할 것이 없다)
        _currentDate = today;

        // 날짜 변경과 룰렛 상태 변경을 차례로 알린다
        OnDayChanged?.Invoke();
        OnRouletteChanged?.Invoke(_roulette);
        return true;
    }

    public void Initialize(IReadOnlyList<RouletteSlotSpec> slots, int dailySpins, float spinDurationSeconds, IRouletteRepository repository, IClock clock)
    {
        // 빠진 저장소와 시계는 받을 수 없다
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _clock = clock ?? throw new ArgumentNullException(nameof(clock));

        // 기획 값을 검사해 잘못된 값은 기본값으로 바꾼다
        ApplySpec(slots, dailySpins, spinDurationSeconds);

        // 지금 알고 있는 날짜를 오늘 KST 날짜로 채우고, 저장된 룰렛 기록을 불러온다
        _currentDate = Today;
        _roulette = _repository.Load(DailySpins);
    }

    // 기획 값을 검사해 6칸, 하루 횟수, 회전 시간을 정한다. 잘못된 값은 에러 로그를 남기고 기본값으로 바꾼다
    private void ApplySpec(IReadOnlyList<RouletteSlotSpec> slots, int dailySpins, float spinDurationSeconds)
    {
        // 칸 수가 6이 아니면 에러 로그를 남긴다(모자란 칸은 기본값으로 채우고 남는 칸은 버린다)
        int count = slots == null ? 0 : slots.Count;
        if (count != RouletteDraw.SlotCount)
        {
            Debug.LogError($"{nameof(RouletteManager)}: 룰렛 칸은 {RouletteDraw.SlotCount}개여야 합니다({count}개). 모자란 칸은 기본값으로 채우고 남는 칸은 버립니다.");
        }

        // 칸마다 검사해 잘못된 칸은 같은 번호의 기본값으로 바꾸고, 가중치와 합을 구한다
        _slots.Clear();
        _weights.Clear();
        _totalWeight = 0;
        for (int i = 0; i < RouletteDraw.SlotCount; i++)
        {
            RouletteSlotSpec slot = i < count ? slots[i] : RouletteDraw.GetDefaultSlot(i);
            if (!IsValidSlot(slot))
            {
                Debug.LogError($"{nameof(RouletteManager)}: [{i}번 칸] 잘못된 값이라 기본값으로 바꿉니다: {Describe(slot)}");
                slot = RouletteDraw.GetDefaultSlot(i);
            }
            _slots.Add(slot);
            _weights.Add(slot.Weight);
            _totalWeight += slot.Weight;
        }

        // 하루 횟수가 0 이하이면 기본값으로 바꾼다
        DailySpins = dailySpins;
        if (dailySpins <= 0)
        {
            Debug.LogError($"{nameof(RouletteManager)}: 하루 횟수는 1 이상이어야 해 {RouletteDraw.DefaultDailySpins}번으로 바꿉니다: {dailySpins}");
            DailySpins = RouletteDraw.DefaultDailySpins;
        }

        // 회전 시간이 0 이하(또는 숫자가 아니면)이면 기본값으로 바꾼다
        SpinDurationSeconds = spinDurationSeconds;
        if (!(spinDurationSeconds > 0) || float.IsInfinity(spinDurationSeconds))
        {
            Debug.LogError($"{nameof(RouletteManager)}: 회전 시간은 0보다 커야 해 {RouletteDraw.DefaultSpinDurationSeconds}초로 바꿉니다: {spinDurationSeconds}");
            SpinDurationSeconds = RouletteDraw.DefaultSpinDurationSeconds;
        }
    }

    // 칸이 비어 있지 않고, 재화가 골드·젬이고, 개수와 가중치가 1 이상이어야 쓸 수 있다
    private static bool IsValidSlot(RouletteSlotSpec slot)
    {
        return slot != null
            && (slot.CurrencyType == CurrencyType.Gold || slot.CurrencyType == CurrencyType.Gem)
            && slot.Amount > 0
            && slot.Weight > 0;
    }

    private static string Describe(RouletteSlotSpec slot)
    {
        return slot == null ? "비어 있음" : $"{slot.CurrencyType} / 개수 {slot.Amount} / 가중치 {slot.Weight}";
    }

    public IReadOnlyRoulette Get()
    {
        // 읽기 전용으로 룰렛 상태를 내보낸다
        return _roulette;
    }

    public Currency GetReward(int slotIndex)
    {
        // 칸 번호의 보상을 재화 값으로 돌려준다
        return _slots[slotIndex].ToReward();
    }

    public bool TrySpin(out RouletteSpinResult result)
    {
        // 초기화 전이거나 오늘 남은 횟수가 없으면 저장도 알림도 하지 않는다
        result = default;
        if (_repository == null || !_roulette.TryUseSpin(Today)) return false;

        // 가중치 합 범위의 난수로 칸을 뽑는다
        int slotIndex = RouletteDraw.Pick(_weights, UnityEngine.Random.Range(0, _totalWeight));
        result = new RouletteSpinResult(slotIndex, GetReward(slotIndex));

        // 줄어든 횟수를 저장하고 알린다
        _repository.Save(_roulette);
        OnRouletteChanged?.Invoke(_roulette);
        return true;
    }
}
