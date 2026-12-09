using System;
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
        throw new NotImplementedException();
    }

    private void OnDestroy()
    {
        throw new NotImplementedException();
    }

    private void Refresh()
    {
        throw new NotImplementedException();
    }

    private void OnFeverStarted()
    {
        throw new NotImplementedException();
    }

    private void OnFeverEnded()
    {
        throw new NotImplementedException();
    }
}
