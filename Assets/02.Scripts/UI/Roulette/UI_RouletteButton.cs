using UnityEngine;
using UnityEngine.UI;

// HUD의 룰렛 버튼으로 팝업을 열고, 오늘 남은 횟수가 있으면 RedDot을 켜는 UI. 회전 중에는 RedDot을 바꾸지 않는다.
public class UI_RouletteButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private UI_RoulettePopup _popup;
    [SerializeField] private GameObject _redDot;

    private void Start()
    {
        // 버튼을 누르면 팝업을 연다
        _button.onClick.AddListener(_popup.Open);

        // 룰렛 상태가 바뀌거나 회전이 끝나면 RedDot을 다시 정하도록 구독한다
        RouletteManager.Instance.OnRouletteChanged += OnRouletteChanged;
        _popup.OnSpinFinished += Refresh;

        // RedDot 초기값을 정한다
        Refresh();
    }

    private void OnDestroy()
    {
        // 버튼과 팝업 연결을 푼다
        _button.onClick.RemoveListener(_popup.Open);
        if (_popup != null)
        {
            _popup.OnSpinFinished -= Refresh;
        }

        // 매니저가 아직 남아 있으면 구독을 푼다
        if (RouletteManager.Instance != null)
        {
            RouletteManager.Instance.OnRouletteChanged -= OnRouletteChanged;
        }
    }

    private void OnRouletteChanged(IReadOnlyRoulette roulette)
    {
        // 회전 중에는 누르기 전 값을 그대로 두고, 회전이 끝날 때 다시 그린다
        if (_popup.IsSpinning) return;
        Refresh();
    }

    private void Refresh()
    {
        // 오늘 남은 횟수가 있으면 RedDot을 켠다
        _redDot.SetActive(RouletteManager.Instance.CanSpinToday);
    }
}
