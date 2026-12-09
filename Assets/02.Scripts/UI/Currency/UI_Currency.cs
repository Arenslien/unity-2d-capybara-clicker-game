using TMPro;
using UnityEngine;

// CurrencyManager의 재화 변경 이벤트를 구독해 골드·젬 텍스트를 갱신하는 UI.
// 보류(Hold)한 금액은 풀(Release) 때까지 화면 숫자에서 빼고 보여 준다(룰렛 회전 중 보상을 늦게 보여 줄 때 쓴다).
public class UI_Currency : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _goldText;
    [SerializeField] private TextMeshProUGUI _gemText;

    // 재화 종류별 보류 금액
    private readonly double[] _held = new double[(int)CurrencyType.Count];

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

    public void Hold(Currency amount)
    {
        // 보류 금액을 더하고 다시 그린다
        _held[(int)amount.Type] += amount.Amount;
        Refresh();
    }

    public void Release(Currency amount)
    {
        // 보류 금액을 빼고(0 아래로는 내려가지 않는다) 다시 그린다
        int index = (int)amount.Type;
        _held[index] = System.Math.Max(0, _held[index] - amount.Amount);
        Refresh();
    }

    private void Refresh()
    {
        // 매니저가 없으면 그릴 수 없다
        if (CurrencyManager.Instance == null) return;

        // 골드와 젬을 잔액 − 보류 금액으로 표시한다
        _goldText.text = GetShown(CurrencyType.Gold).ToFormattedString();
        _gemText.text = GetShown(CurrencyType.Gem).ToFormattedString();
    }

    // 화면에 보여 줄 금액(잔액 − 보류 금액, 0 아래로는 내려가지 않는다)
    private Currency GetShown(CurrencyType type)
    {
        return CurrencyManager.Instance.Get(type) - new Currency(type, _held[(int)type]);
    }
}
