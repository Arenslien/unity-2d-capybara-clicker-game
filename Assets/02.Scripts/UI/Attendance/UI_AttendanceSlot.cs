using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 출석 팝업의 칸 하나(Day, Amount, Coin)에 일차와 보상을 채우는 UI.
public class UI_AttendanceSlot : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _dayText;
    [SerializeField] private TextMeshProUGUI _amountText;
    [SerializeField] private Image _coinImage;

    public void SetReward(int day, Currency reward, Sprite icon)
    {
        throw new NotImplementedException();
    }
}
