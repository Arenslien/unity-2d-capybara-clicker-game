using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 룰렛 팝업을 열고 닫으며, 6칸의 보상과 남은 횟수를 보여 주고, 돌리기를 맡긴 뒤 결과 칸에 멈추는 회전 연출을 하는 UI.
// 결과는 누르는 순간 확정되고, 화면(결과 문구·남은 횟수·HUD 재화)은 회전이 멈춘 뒤에 바뀐다.
public class UI_RoulettePopup : MonoBehaviour
{
    private const string NoSpinsMessage = "내일 다시 돌릴 수 있어요";

    [SerializeField] private Button _closeButton;
    [SerializeField] private Button _spinButton;
    [SerializeField] private TextMeshProUGUI _remainingText;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private RectTransform _wheel;
    [SerializeField] private Image[] _icons;
    [SerializeField] private TextMeshProUGUI[] _amounts;
    [SerializeField] private Sprite _goldIcon;
    [SerializeField] private Sprite _gemIcon;
    [SerializeField] private UI_Currency _currencyView;

    // 0번 칸 가운데가 Pin(위쪽)에서 반시계 방향으로 몇 도에 있는지, 다음 칸이 몇 도씩 떨어져 있는지(반시계가 +)
    [SerializeField] private float _firstSlotAngle = 30f;
    [SerializeField] private float _slotAngleStep = 60f;

    // 결과 칸에 멈추기 전에 더 도는 바퀴 수와 회전 방향
    [SerializeField] private int _extraTurns = 5;
    [SerializeField] private bool _spinClockwise = true;

    private SpinRouletteUseCase _spinUseCase;
    private Tween _spinTween;
    private RouletteSpinResult _pendingResult;
    private float _spinStartTime;
    private bool _isStarted;

    // 회전 중인지. 회전 중에는 팝업과 HUD 버튼이 룰렛 변경을 화면에 반영하지 않는다
    public bool IsSpinning { get; private set; }

    // 회전이 멈추고 결과를 보여 준 뒤 알린다
    public event Action OnSpinFinished;

    private void Start()
    {
        // 칸이 6개씩 연결되어 있어야 한다
        if (_icons == null || _icons.Length != RouletteDraw.SlotCount || _amounts == null || _amounts.Length != RouletteDraw.SlotCount)
        {
            throw new InvalidOperationException($"{nameof(UI_RoulettePopup)}에는 아이콘과 개수 글자가 {RouletteDraw.SlotCount}개씩 연결되어야 합니다.");
        }

        // 칸마다 기획 값의 개수와 재화 아이콘을 채운다
        RouletteManager rouletteManager = RouletteManager.Instance;
        for (int i = 0; i < RouletteDraw.SlotCount; i++)
        {
            Currency reward = rouletteManager.GetReward(i);
            _amounts[i].text = reward.ToFormattedString();
            _icons[i].sprite = reward.Type == CurrencyType.Gold ? _goldIcon : _gemIcon;
        }

        // 돌리기 유스케이스를 만들고, 닫기·돌리기 버튼을 연결한다
        _spinUseCase = new SpinRouletteUseCase();
        _closeButton.onClick.AddListener(Close);
        _spinButton.onClick.AddListener(OnSpinClicked);

        // 룰렛 상태가 바뀌면 다시 그리도록 구독하고, 지금 상태로 한 번 그린다
        rouletteManager.OnRouletteChanged += OnRouletteChanged;
        _isStarted = true;
        ResetView();
    }

    private void OnEnable()
    {
        // 다시 열 때마다 처음 모습으로 그린다(처음 열 때는 Start가 그린다)
        if (_isStarted) ResetView();
    }

    public void Open()
    {
        // 팝업을 켠다
        gameObject.SetActive(true);
    }

    public void Close()
    {
        // 회전 중에는 닫지 않는다
        if (IsSpinning) return;
        gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        // 회전 중에 사라지면 연출을 멈추고 보류한 보상을 반드시 푼다
        _spinTween?.Kill();
        if (IsSpinning && _currencyView != null)
        {
            _currencyView.Release(_pendingResult.Reward);
        }

        // 버튼 연결을 푼다
        _closeButton.onClick.RemoveListener(Close);
        _spinButton.onClick.RemoveListener(OnSpinClicked);

        // 매니저가 아직 남아 있으면 구독을 푼다
        if (RouletteManager.Instance != null)
        {
            RouletteManager.Instance.OnRouletteChanged -= OnRouletteChanged;
        }
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        // 앱으로 돌아왔을 때 회전 시간이 지났으면 결과 칸에 멈춘다
        if (hasFocus) CompleteSpinIfOverdue();
    }

    private void OnApplicationPause(bool pauseStatus)
    {
        // 일시정지가 풀렸을 때 회전 시간이 지났으면 결과 칸에 멈춘다
        if (!pauseStatus) CompleteSpinIfOverdue();
    }

    // 회전 중이고 회전 시작부터 실제 시간으로 회전 시간이 지났으면 연출을 끝까지 건너뛴다
    private void CompleteSpinIfOverdue()
    {
        if (!IsSpinning || _spinTween == null) return;
        if (Time.realtimeSinceStartup - _spinStartTime < RouletteManager.Instance.SpinDurationSeconds) return;
        _spinTween.Complete();
    }

    // 열 때의 모습: Wheel은 처음 각도, 문구는 비우거나(남은 횟수가 0이면) 안내 문구, 남은 횟수와 버튼은 지금 상태
    private void ResetView()
    {
        _wheel.localRotation = Quaternion.identity;
        _messageText.text = RouletteManager.Instance.RemainingToday > 0 ? string.Empty : NoSpinsMessage;
        RefreshState();
    }

    private void OnRouletteChanged(IReadOnlyRoulette roulette)
    {
        // 회전 중에는 누르기 전 값을 그대로 두고, 회전이 끝날 때 다시 그린다
        if (IsSpinning) return;

        // 남은 횟수와 버튼을 다시 그리고, 안내 문구를 남은 횟수에 맞춘다
        RefreshState();
        bool hasSpins = RouletteManager.Instance.RemainingToday > 0;
        if (!hasSpins && string.IsNullOrEmpty(_messageText.text))
        {
            _messageText.text = NoSpinsMessage;
        }
        else if (hasSpins && _messageText.text == NoSpinsMessage)
        {
            _messageText.text = string.Empty;
        }
    }

    // 남은 횟수 글자와 버튼 상태를 매니저의 지금 상태로 그린다
    private void RefreshState()
    {
        RouletteManager rouletteManager = RouletteManager.Instance;
        int remaining = rouletteManager.RemainingToday;
        _remainingText.text = $"남은 횟수: {remaining}/{rouletteManager.DailySpins}";
        _spinButton.interactable = !IsSpinning && remaining > 0;
        _closeButton.interactable = !IsSpinning;
    }

    private void OnSpinClicked()
    {
        // 회전 중이면 다시 돌리지 않는다
        if (IsSpinning) return;

        // 회전 중으로 먼저 표시해, 기록하며 나가는 변경 알림이 화면에 반영되지 않게 한다
        IsSpinning = true;
        if (!_spinUseCase.Execute(out RouletteSpinResult result))
        {
            // 돌리지 못했으면 지금 상태로 다시 그린다
            IsSpinning = false;
            RefreshState();
            return;
        }

        // 지급한 보상은 회전이 멈출 때까지 HUD 숫자에서 빼 둔다
        _pendingResult = result;
        _currencyView.Hold(result.Reward);

        // 회전하는 동안 버튼을 잠근다(문구와 남은 횟수는 누르기 전 값 그대로 둔다)
        _spinButton.interactable = false;
        _closeButton.interactable = false;

        // 결과 칸 가운데가 Pin에 오도록 몇 바퀴 더 돌다가 천천히 멈춘다
        _spinStartTime = Time.realtimeSinceStartup;
        float targetAngle = GetTargetAngle(result.SlotIndex);
        _spinTween = _wheel
            .DOLocalRotate(new Vector3(0f, 0f, targetAngle), RouletteManager.Instance.SpinDurationSeconds, RotateMode.FastBeyond360)
            .SetEase(Ease.OutQuart)
            .OnComplete(FinishSpin);
    }

    // 지금 각도에서 회전 방향으로 몇 바퀴 더 돌아 결과 칸 가운데가 위(Pin)에 오는 최종 각도를 구한다
    private float GetTargetAngle(int slotIndex)
    {
        // 칸 가운데를 위로 가져오려면 Wheel의 각도가 −(칸 각도)와 같아야 한다
        float current = _wheel.localEulerAngles.z;
        float slotAngle = _firstSlotAngle + _slotAngleStep * slotIndex;
        if (_spinClockwise)
        {
            float delta = Mathf.Repeat(current + slotAngle, 360f);
            return current - delta - 360f * _extraTurns;
        }

        float counterDelta = Mathf.Repeat(-slotAngle - current, 360f);
        return current + counterDelta + 360f * _extraTurns;
    }

    private void FinishSpin()
    {
        // 회전을 끝내고 보류한 보상을 HUD에 보여 준다
        IsSpinning = false;
        _spinTween = null;
        _currencyView.Release(_pendingResult.Reward);

        // 결과 문구를 보여 주고 남은 횟수와 버튼을 지금 상태로 다시 그린다
        string currencyName = _pendingResult.Reward.Type == CurrencyType.Gold ? "골드" : "젬";
        _messageText.text = $"+{_pendingResult.Reward.ToFormattedString()} {currencyName} 획득!";
        RefreshState();

        // 회전이 끝났음을 알린다(HUD 버튼이 RedDot을 다시 정한다)
        OnSpinFinished?.Invoke();
    }
}
