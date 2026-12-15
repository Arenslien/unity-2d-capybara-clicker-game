using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 출석 팝업을 열고 닫으며, 7칸에 보상과 계정의 출석 상태를 보여 주고 오늘 보상을 받게 하는 UI.
public class UI_AttendancePopup : MonoBehaviour
{
    private const string ClaimableLabel = "보상 수령";
    private const string ClaimedLabel = "수령 완료";
    private const string ClaimableMessage = "오늘 출석 보상을 받으세요.";
    private const string ClaimedMessage = "내일 다시 와 주세요.";

    [SerializeField] private Button _closeButton;
    [SerializeField] private UI_AttendanceSlot[] _slots;
    [SerializeField] private Sprite _goldIcon;
    [SerializeField] private Sprite _gemIcon;
    [SerializeField] private Button _claimButton;
    [SerializeField] private TextMeshProUGUI _claimLabel;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private GameObject _confetti;
    [SerializeField] private float _confettiSeconds;

    private ClaimAttendanceRewardUseCase _claimUseCase;

    private void Start()
    {
        // 칸이 사이클 일수만큼 연결되어 있어야 한다
        if (_slots == null || _slots.Length != Attendance.CycleDays)
        {
            throw new InvalidOperationException($"{nameof(UI_AttendancePopup)}에는 칸이 {Attendance.CycleDays}개 연결되어야 합니다: {(_slots == null ? 0 : _slots.Length)}개");
        }

        // 칸마다 그 일차의 보상과 재화 아이콘을 채우고, 보상 목록이 바뀌면 다시 채우도록 구독한다
        AttendanceManager attendanceManager = AttendanceManager.Instance;
        RefreshRewards();
        attendanceManager.OnRewardsChanged += RefreshRewards;

        // 수령 유스케이스를 만들고, 닫기·수령 버튼을 연결한다
        _claimUseCase = new ClaimAttendanceRewardUseCase();
        _closeButton.onClick.AddListener(Close);
        _claimButton.onClick.AddListener(OnClaimClicked);

        // 축하 연출은 꺼 둔 채 시작한다
        _confetti.SetActive(false);

        // 출석 상태가 바뀌면 다시 그리도록 구독하고, 지금 상태로 한 번 그린다
        attendanceManager.OnAttendanceChanged += Refresh;
        Refresh(attendanceManager.Get());
    }

    public void Open()
    {
        // 팝업을 켠다(처음 켜질 때 Start에서 칸을 채운다)
        gameObject.SetActive(true);
    }

    public void Close()
    {
        // 꺼지면 코루틴이 멈추므로 축하 연출도 함께 끄고 팝업을 끈다
        _confetti.SetActive(false);
        gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        // 버튼 연결을 푼다
        _closeButton.onClick.RemoveListener(Close);
        _claimButton.onClick.RemoveListener(OnClaimClicked);

        // 매니저가 아직 남아 있으면 구독을 푼다
        if (AttendanceManager.Instance != null)
        {
            AttendanceManager.Instance.OnAttendanceChanged -= Refresh;
            AttendanceManager.Instance.OnRewardsChanged -= RefreshRewards;
        }
    }

    private void RefreshRewards()
    {
        // 칸마다 그 일차의 보상과 재화 아이콘을 채운다
        AttendanceManager attendanceManager = AttendanceManager.Instance;
        for (int i = 0; i < _slots.Length; i++)
        {
            int day = i + 1;
            Currency reward = attendanceManager.GetReward(day);
            Sprite icon = reward.Type == CurrencyType.Gold ? _goldIcon : _gemIcon;
            _slots[i].SetReward(day, reward, icon);
        }
    }

    private void Refresh(IReadOnlyAttendance attendance)
    {
        // 오늘 받을 수 있는지는 오늘 날짜를 아는 매니저에게 묻는다
        bool canClaim = AttendanceManager.Instance.CanClaimToday;

        // 받은 칸에는 체크를, 오늘 받을 다음 칸에는 강조를 켠다
        for (int i = 0; i < _slots.Length; i++)
        {
            _slots[i].SetState(i < attendance.ClaimedCount, canClaim && i == attendance.ClaimedCount);
        }

        // 받을 수 있을 때만 수령 버튼을 켜고, 버튼 글자와 안내 문구를 맞춘다
        _claimButton.interactable = canClaim;
        _claimLabel.text = canClaim ? ClaimableLabel : ClaimedLabel;
        _messageText.text = canClaim ? ClaimableMessage : ClaimedMessage;
    }

    private void OnClaimClicked()
    {
        // 받지 못했으면 아무것도 하지 않는다(칸·버튼은 OnAttendanceChanged로 갱신된다)
        if (!_claimUseCase.Execute()) return;

        // 받았으면 축하 연출을 잠깐 보여 준다
        StartCoroutine(ShowConfetti());
    }

    private IEnumerator ShowConfetti()
    {
        // 정해진 시간 동안만 축하 연출을 켠다
        _confetti.SetActive(true);
        yield return new WaitForSeconds(_confettiSeconds);
        _confetti.SetActive(false);
    }
}
