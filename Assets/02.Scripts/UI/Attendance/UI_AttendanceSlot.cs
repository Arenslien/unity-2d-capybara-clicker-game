using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 출석 팝업의 칸 하나(Day, Amount, Coin)에 일차와 보상을 채우는 UI.
public class UI_AttendanceSlot : MonoBehaviour
{
    // 프리팹의 Day 글자는 넘치는 줄을 Amount로 보내도록 연결되어 있어(TMP Linked overflow), 두 줄을 Day에 함께 적는다
    [SerializeField] private TextMeshProUGUI _dayText;
    [SerializeField] private Image _coinImage;
    [SerializeField] private GameObject _check;
    [SerializeField] private GameObject _highlight;

    public void SetReward(int day, Currency reward, Sprite icon)
    {
        // 첫 줄은 일차, 둘째 줄은 금액이다(둘째 줄이 Amount에 나온다)
        _dayText.text = $"{day}일차\n+{reward.ToFormattedString()}";

        // 재화 아이콘을 바꾼다
        _coinImage.sprite = icon;
    }

    public void SetState(bool isClaimed, bool isReady)
    {
        // 받은 칸이면 체크를, 오늘 받을 칸이면 강조를 켠다
        _check.SetActive(isClaimed);
        _highlight.SetActive(isReady);
    }
}
