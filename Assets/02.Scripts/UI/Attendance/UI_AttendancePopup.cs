using System;
using UnityEngine;
using UnityEngine.UI;

// 출석 팝업을 열고 닫으며, 7칸에 보상 테이블의 보상을 채우는 UI.
public class UI_AttendancePopup : MonoBehaviour
{
    [SerializeField] private Button _closeButton;
    [SerializeField] private UI_AttendanceSlot[] _slots;
    [SerializeField] private Sprite _goldIcon;
    [SerializeField] private Sprite _gemIcon;

    private void Start()
    {
        throw new NotImplementedException();
    }

    public void Open()
    {
        throw new NotImplementedException();
    }

    public void Close()
    {
        throw new NotImplementedException();
    }
}
