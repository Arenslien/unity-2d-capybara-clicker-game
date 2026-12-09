using System;

// 피버 기획 값과 채운 클릭 수를 들고 게이지 규칙(충전, 비율, 퍼센트)을 맡는 엔티티.
public class Fever : IReadOnlyFever
{
    private readonly FeverSpec _spec;
    private int _chargedClicks;

    public int ChargedClicks => _chargedClicks;

    public int RequiredClicks => _spec.RequiredClicks;

    // 게이지 비율 = 채운 클릭 수 / 필요 클릭 수 (0~1)
    public float GaugeRatio => (float)_chargedClicks / _spec.RequiredClicks;

    // 게이지 퍼센트 = 채운 클릭 수 × 100 / 필요 클릭 수 (정수 나눗셈으로 내림)
    public int GaugePercent => _chargedClicks * 100 / _spec.RequiredClicks;

    // 피버 시작은 다음 이슈에서 다루므로 지금은 항상 꺼져 있다
    public bool IsActive => false;

    // 피버가 꺼져 있으므로 배율은 항상 1이다
    public double DamageMultiplier => 1d;

    public Fever(FeverSpec spec)
    {
        // 기획 값이 없으면 만들 수 없다
        if (spec == null)
        {
            throw new ArgumentNullException(nameof(spec));
        }

        // 기획 값이 말이 되는지 확인한다(NaN도 걸리도록 부정형으로 비교한다)
        if (spec.RequiredClicks <= 0)
        {
            throw new ArgumentException($"필요 클릭 수(RequiredClicks)는 0보다 커야 합니다: {spec.RequiredClicks}", nameof(spec));
        }

        if (!(spec.DurationSeconds > 0))
        {
            throw new ArgumentException($"피버 시간(DurationSeconds)은 0보다 커야 합니다: {spec.DurationSeconds}", nameof(spec));
        }

        if (!(spec.DamageMultiplier > 1))
        {
            throw new ArgumentException($"대미지 배율(DamageMultiplier)은 1보다 커야 합니다: {spec.DamageMultiplier}", nameof(spec));
        }

        // 기획 값과 클릭 0으로 시작한다
        _spec = spec;
        _chargedClicks = 0;
    }

    public bool TryCharge()
    {
        // 게이지가 이미 가득 찼으면 채우지 않는다
        if (_chargedClicks >= _spec.RequiredClicks) return false;

        // 클릭 하나를 채운다
        _chargedClicks++;
        return true;
    }
}
