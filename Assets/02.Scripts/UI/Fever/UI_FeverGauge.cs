using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// FeverManager의 알림을 구독해 피버 게이지의 채움과 퍼센트를 보여 주고, 피버 동안 게이지를 줄이다 끝나면 비우는 UI.
public class UI_FeverGauge : MonoBehaviour
{
    [SerializeField] private Image _fill;
    [SerializeField] private TextMeshProUGUI _percentText;
    [SerializeField] private RectTransform _banner;

    [Header("배너 펀치 (DOPunchScale)")]
    [SerializeField] private float _bannerPunchScale = 0.2f;
    [SerializeField] private float _bannerPunchDuration = 0.15f;
    [SerializeField] private int _bannerPunchVibrato = 5;
    [SerializeField] private float _bannerPunchElasticity = 0.5f;

    private void Start()
    {
        // 게이지 변경·피버 시작·피버 끝 알림을 구독한다
        FeverManager.Instance.OnFeverGaugeChanged += Refresh;
        FeverManager.Instance.OnFeverStarted += OnFeverStarted;
        FeverManager.Instance.OnFeverEnded += OnFeverEnded;

        // 처음 게이지를 표시하고 배너는 끈다
        Refresh();
        _banner.gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        // 진행 중인 Tween을 끊는다
        _fill.DOKill();
        _banner.DOKill();

        // 매니저가 먼저 사라졌으면 해제할 것이 없다
        if (FeverManager.Instance == null) return;

        // 구독을 해제한다
        FeverManager.Instance.OnFeverGaugeChanged -= Refresh;
        FeverManager.Instance.OnFeverStarted -= OnFeverStarted;
        FeverManager.Instance.OnFeverEnded -= OnFeverEnded;
    }

    private void Refresh()
    {
        // 채운 비율과 퍼센트를 표시한다
        IReadOnlyFever fever = FeverManager.Instance.Fever;
        _fill.fillAmount = fever.GaugeRatio;
        _percentText.text = $"{fever.GaugePercent}%";
    }

    private void OnFeverStarted()
    {
        // 게이지를 가득 채운 뒤 피버 시간 동안 0까지 고르게 줄인다
        _fill.DOKill();
        _fill.fillAmount = 1f;
        _fill.DOFillAmount(0f, FeverManager.Instance.Fever.DurationSeconds).SetEase(Ease.Linear);

        // 피버 동안 퍼센트는 감춘다
        _percentText.gameObject.SetActive(false);

        // 배너를 켜고 크기를 되돌린 뒤 펀치를 한 번 재생한다
        _banner.gameObject.SetActive(true);
        _banner.DOKill();
        _banner.localScale = Vector3.one;
        _banner.DOPunchScale(Vector3.one * _bannerPunchScale, _bannerPunchDuration, _bannerPunchVibrato, _bannerPunchElasticity);
    }

    private void OnFeverEnded()
    {
        // 줄이던 Tween을 끊고, 퍼센트를 다시 보이며 비운 게이지를 표시한다
        _fill.DOKill();
        _percentText.gameObject.SetActive(true);
        Refresh();

        // 배너 크기를 되돌리고 끈다
        _banner.DOKill();
        _banner.localScale = Vector3.one;
        _banner.gameObject.SetActive(false);
    }
}
