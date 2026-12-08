using System;
using UnityEngine;
using UnityEngine.UI;

// HUD의 출석 버튼을 누르면 출석 팝업을 여는 UI.
public class UI_AttendanceButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private UI_AttendancePopup _popup;

    private void Start()
    {
        throw new NotImplementedException();
    }

    private void OnDestroy()
    {
        throw new NotImplementedException();
    }
}
