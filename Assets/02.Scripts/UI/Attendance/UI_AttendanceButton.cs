using UnityEngine;
using UnityEngine.UI;

// HUD의 출석 버튼을 누르면 출석 팝업을 여는 UI.
public class UI_AttendanceButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private UI_AttendancePopup _popup;

    private void Start()
    {
        // 버튼을 누르면 팝업을 연다
        _button.onClick.AddListener(_popup.Open);
    }

    private void OnDestroy()
    {
        // 버튼 연결을 푼다
        _button.onClick.RemoveListener(_popup.Open);
    }
}
