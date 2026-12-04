using TMPro;
using UnityEngine;

// CurrencyManager의 재화 변경 이벤트를 구독해 골드·젬 텍스트를 갱신하는 UI
public class UI_Currency : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _goldText;
    [SerializeField] private TextMeshProUGUI _gemText;

    private void Start()
    {
        // 재화가 바뀔 때만 갱신하도록 구독한다
        CurrencyManager.Instance.OnCurrencyChanged += Refresh;

        // 처음 값을 한 번 표시한다
        Refresh();
    }

    private void OnDestroy()
    {
        // 매니저가 먼저 사라졌으면 해제할 것이 없다
        if (CurrencyManager.Instance == null) return;

        // 구독을 해제한다
        CurrencyManager.Instance.OnCurrencyChanged -= Refresh;
    }

    private void Refresh()
    {
        // 골드와 젬을 텍스트에 표시한다
        _goldText.text = CurrencyManager.Instance.Get(CurrencyType.Gold).ToFormattedString();
        _gemText.text = CurrencyManager.Instance.Get(CurrencyType.Gem).ToFormattedString();
    }
}