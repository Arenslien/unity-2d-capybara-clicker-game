using System;
using DG.Tweening;
using TMPro;
using UnityEngine;

// 맞은 자리에 대미지 숫자를 튀어나오게 띄웠다가 올라가며 사라지면 풀로 돌아가는 플로터
public class DamageFloater : MonoBehaviour
{
    [Header("글자")]
    [SerializeField] private TextMeshPro _damageText;

    [Header("클릭 종류별 모양")]
    [SerializeField] private Color _manualColor = Color.white;
    [SerializeField] private float _manualScale = 1f;
    [SerializeField] private Color _autoColor = new Color(0.53f, 0.81f, 0.98f);
    [SerializeField] private float _autoScale = 0.85f;

    [Header("튀어나오기")]
    [SerializeField] private float _popDuration = 0.2f;
    [SerializeField] private float _popStartRatio = 0.3f;

    [Header("올라가며 사라지기")]
    [SerializeField] private float _riseDuration = 0.8f;
    [SerializeField] private float _riseDistance = 1f;
    [SerializeField] private float _fadeDelay = 0.4f;

    private Sequence _sequence;
    private Action<DamageFloater> _release;

    private void Awake()
    {
        // 글자 칸이 비어 있으면 알린다
        if (_damageText == null)
        {
            Debug.LogError("DamageFloater: Damage Text 칸이 비어 있습니다. 자식 DamageText의 TextMeshPro를 연결하세요.", this);
        }
    }

    private void OnDestroy()
    {
        // 오브젝트가 먼저 사라지면 남은 Tween을 끊는다
        _sequence?.Kill();
    }

    public void Initialize(Action<DamageFloater> release)
    {
        // 다 떴을 때 돌아갈 곳을 기억한다
        _release = release;
    }

    public void Show(ClickInfo clickInfo)
    {
        // 풀에서 다시 꺼냈을 때 남은 Tween이 있으면 끊는다
        _sequence?.Kill();

        // 클릭 종류에 맞는 색과 크기를 고른다
        bool isManual = clickInfo.ClickType == ClickType.Manual;
        Color color = isManual ? _manualColor : _autoColor;
        Vector3 targetScale = Vector3.one * (isManual ? _manualScale : _autoScale);

        // 맞은 자리에 대미지 글자를 적는다
        transform.position = clickInfo.HitPosition;
        _damageText.text = "+" + clickInfo.Damage.ToFormattedString();
        _damageText.color = color;
        transform.localScale = targetScale * _popStartRatio;

        // 튀어나오기, 올라가기, 흐려지기를 한 Sequence로 묶는다
        _sequence = DOTween.Sequence();
        _sequence.Insert(0f, transform.DOScale(targetScale, _popDuration).SetEase(Ease.OutBack));
        _sequence.Insert(0f, transform.DOMoveY(transform.position.y + _riseDistance, _riseDuration));
        _sequence.Insert(_fadeDelay, DOTween.To(() => _damageText.alpha, alpha => _damageText.alpha = alpha, 0f, _riseDuration - _fadeDelay));

        // 다 끝나면 풀로 돌아간다
        _sequence.OnComplete(() => _release?.Invoke(this));
    }
}
