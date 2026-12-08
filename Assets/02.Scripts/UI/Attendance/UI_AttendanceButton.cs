using UnityEngine;
using UnityEngine.UI;

// HUD의 출석 버튼으로 팝업을 열고, 오늘 받을 보상이 있으면 RedDot을 켜고 팝업을 자동으로 여는 UI.
public class UI_AttendanceButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private UI_AttendancePopup _popup;
    [SerializeField] private GameObject _redDot;

    private void Start()
    {
        // 버튼을 누르면 팝업을 연다
        _button.onClick.AddListener(_popup.Open);

        // 출석 상태가 바뀌거나 날짜가 바뀌면 알림을 다시 정하도록 구독한다
        AttendanceManager attendanceManager = AttendanceManager.Instance;
        attendanceManager.OnAttendanceChanged += Refresh;
        attendanceManager.OnDayChanged += OnDayChanged;

        // RedDot 초기값을 정하고, 오늘 받을 보상이 있으면 팝업을 연다
        Refresh(attendanceManager.Get());
        if (attendanceManager.CanClaimToday)
        {
            _popup.Open();
        }
    }

    private void OnDestroy()
    {
        // 버튼 연결을 푼다
        _button.onClick.RemoveListener(_popup.Open);

        // 매니저가 아직 남아 있으면 구독을 푼다
        if (AttendanceManager.Instance != null)
        {
            AttendanceManager.Instance.OnAttendanceChanged -= Refresh;
            AttendanceManager.Instance.OnDayChanged -= OnDayChanged;
        }
    }

    private void Refresh(IReadOnlyAttendance attendance)
    {
        // 오늘 받을 수 있으면 RedDot을 켠다(오늘 날짜를 아는 매니저에게 묻는다)
        _redDot.SetActive(AttendanceManager.Instance.CanClaimToday);
    }

    private void OnDayChanged()
    {
        // 날짜가 바뀌어 받을 보상이 생겼으면 팝업을 연다
        if (AttendanceManager.Instance.CanClaimToday)
        {
            _popup.Open();
        }
    }
}
