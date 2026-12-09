using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// FeverManager의 게이지 변경 알림을 구독해 피버 게이지의 채움과 퍼센트를 보여 주는 UI.
public class UI_FeverGauge : MonoBehaviour
{
    [SerializeField] private Image _fill;
    [SerializeField] private TextMeshProUGUI _percentText;
    [SerializeField] private RectTransform _banner;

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
}
