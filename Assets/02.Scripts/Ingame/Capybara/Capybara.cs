using DG.Tweening;
using UnityEngine;

// 클릭을 하면 카피바라 맞고 싶다.
public class Capybara : MonoBehaviour
{
    [Header("그림")]
    [SerializeField] private Transform _visual;

    [SerializeField] private float _punchScale = 0.2f;
    [SerializeField] private float _punchDuration = 0.15f;
    [SerializeField] private int _punchVibrato = 5;
    [SerializeField] private float _punchElasticity = 0.5f;


    public void Hit(double damage)
    {
        Debug.Log($"카피바라 맞음! 대미지: {damage}");

        GameManager.Instance.AddGold(damage);

        _visual.DOKill();
        _visual.localScale = Vector3.one;
        _visual.DOPunchScale(Vector3.one * _punchScale, _punchDuration, _punchVibrato, _punchElasticity);
    }
}