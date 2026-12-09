using System;

// 피버 기획 값과 채운 클릭 수를 들고 게이지 규칙(충전, 비율, 퍼센트), 피버 시작(켜짐, 남은 시간, 대미지 배율)과 시간 경과·끝을 맡는 엔티티.
public class Fever : IReadOnlyFever
{
    private readonly FeverSpec _spec;
    private int _chargedClicks;
    private bool _isActive;
    private float _remainingSeconds;

    public int ChargedClicks => _chargedClicks;

    public int RequiredClicks => _spec.RequiredClicks;

    // 게이지 비율 = 채운 클릭 수 / 필요 클릭 수 (0~1)
    public float GaugeRatio => (float)_chargedClicks / _spec.RequiredClicks;

    // 게이지 퍼센트 = 채운 클릭 수 × 100 / 필요 클릭 수 (정수 나눗셈으로 내림)
    public int GaugePercent => _chargedClicks * 100 / _spec.RequiredClicks;

    // 게이지가 가득 차는 충전에서 켜진다
    public bool IsActive => _isActive;

    // 피버 중이면 기획 배율, 아니면 1이다
    public double DamageMultiplier => _isActive ? _spec.DamageMultiplier : 1d;

    // 꺼져 있으면 0, 피버가 켜지는 충전에서 피버 시간으로 채운다
    public float RemainingSeconds => _remainingSeconds;

    // 피버 한 번의 시간(기획 값)
    public float DurationSeconds => _spec.DurationSeconds;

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

        // 기획 값과 클릭 0, 꺼짐, 남은 시간 0으로 시작한다
        _spec = spec;
        _chargedClicks = 0;
        _isActive = false;
        _remainingSeconds = 0f;
    }

    public bool TryCharge()
    {
        // 피버 중이면 채우지 않는다
        if (_isActive) return false;

        // 클릭 하나를 채운다
        _chargedClicks++;

        // 게이지가 가득 차면 피버를 켜고 남은 시간을 피버 시간으로 채운다
        if (_chargedClicks >= _spec.RequiredClicks)
        {
            _isActive = true;
            _remainingSeconds = _spec.DurationSeconds;
        }

        return true;
    }

    public bool Tick(float deltaTime)
    {
        // 흐른 시간이 음수이거나 NaN이면 막는다(NaN도 걸리도록 부정형으로 비교한다)
        if (!(deltaTime >= 0))
        {
            throw new ArgumentOutOfRangeException(nameof(deltaTime), deltaTime, $"흐른 시간(deltaTime)은 0 이상이어야 합니다: {deltaTime}");
        }

        // 피버가 아니면 아무것도 하지 않는다
        if (!_isActive) return false;

        // 남은 시간에서 흐른 시간을 뺀다
        _remainingSeconds -= deltaTime;

        // 아직 남았으면 피버를 이어 간다
        if (_remainingSeconds > 0) return false;

        // 다 지났으면 피버를 끄고 게이지와 남은 시간을 비운다
        _isActive = false;
        _chargedClicks = 0;
        _remainingSeconds = 0f;
        return true;
    }
}
