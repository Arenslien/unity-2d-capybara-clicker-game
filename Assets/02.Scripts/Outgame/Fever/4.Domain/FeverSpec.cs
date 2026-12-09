using System;
using UnityEngine;

// 피버 기획 값 한 줄(필요 클릭 수, 피버 시간, 대미지 배율). Inspector에서 채우고 코드에서는 읽기만 한다.
[Serializable]
public class FeverSpec
{
    [SerializeField] private int _requiredClicks;
    [SerializeField] private float _durationSeconds;
    [SerializeField] private double _damageMultiplier;

    public int RequiredClicks => _requiredClicks;

    public float DurationSeconds => _durationSeconds;

    public double DamageMultiplier => _damageMultiplier;

    public FeverSpec()
    {
        // Unity 직렬화와 Inspector에서 쓰는 빈 생성자다
    }

    public FeverSpec(int requiredClicks, float durationSeconds, double damageMultiplier)
    {
        // 검사하지 않고 그대로 담는다(검사는 Fever 생성자가 맡는다)
        _requiredClicks = requiredClicks;
        _durationSeconds = durationSeconds;
        _damageMultiplier = damageMultiplier;
    }
}
