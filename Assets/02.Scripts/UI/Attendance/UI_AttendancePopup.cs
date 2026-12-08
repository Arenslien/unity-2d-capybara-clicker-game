using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 출석 팝업을 열고 닫으며, 7칸에 보상 테이블의 보상을 채우는 UI.
public class UI_AttendancePopup : MonoBehaviour
{
    [SerializeField] private Button _closeButton;
    [SerializeField] private UI_AttendanceSlot[] _slots;
    [SerializeField] private Sprite _goldIcon;
    [SerializeField] private Sprite _gemIcon;
    [SerializeField] private Button _claimButton;
    [SerializeField] private TextMeshProUGUI _claimLabel;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private GameObject _confetti;
    [SerializeField] private float _confettiSeconds;

    private void Start()
    {
        // 칸이 사이클 일수만큼 연결되어 있어야 한다
        if (_slots == null || _slots.Length != Attendance.CycleDays)
        {
            throw new InvalidOperationException($"{nameof(UI_AttendancePopup)}에는 칸이 {Attendance.CycleDays}개 연결되어야 합니다: {(_slots == null ? 0 : _slots.Length)}개");
        }

        // 칸마다 그 일차의 보상과 재화 아이콘을 채운다
        for (int i = 0; i < _slots.Length; i++)
        {
            int day = i + 1;
            Currency reward = AttendanceManager.Instance.GetReward(day);
            Sprite icon = reward.Type == CurrencyType.Gold ? _goldIcon : _gemIcon;
            _slots[i].SetReward(day, reward, icon);
        }

        // 닫기 버튼을 연결한다
        _closeButton.onClick.AddListener(Close);
    }

    public void Open()
    {
        // 팝업을 켠다(처음 켜질 때 Start에서 칸을 채운다)
        gameObject.SetActive(true);
    }

    public void Close()
    {
        // 팝업을 끈다
        gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        throw new NotImplementedException();
    }

    private void Refresh(IReadOnlyAttendance attendance)
    {
        throw new NotImplementedException();
    }

    private void OnClaimClicked()
    {
        throw new NotImplementedException();
    }
}
