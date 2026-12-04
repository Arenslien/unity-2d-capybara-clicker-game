using System;

// 기획 값(UpgradeSpec) 하나와 지금 레벨을 들고, 비용과 효과를 계산하는 업그레이드 엔티티. 종류(Type)로 구별한다.
public class Upgrade : IReadOnlyUpgrade, IEquatable<Upgrade>
{
    private readonly UpgradeSpec _spec;
    private int _level;

    public UpgradeSpec Spec => _spec;

    public UpgradeType Type => _spec.Type;

    public int Level => _level;

    public bool IsMaxLevel => _level >= _spec.MaxLevel;

    // 지금 레벨의 비용 = 기본 비용 × 비용 증가율^레벨
    public Currency Cost => new Currency(_spec.CostCurrencyType, _spec.BaseCost * Math.Pow(_spec.CostGrowthRate, _level));

    // 지금 효과 = 레벨당 효과 × 레벨
    public double Effect => _spec.EffectPerLevel * _level;

    public Upgrade(UpgradeSpec spec, int level)
    {
        // 기획 값이 없으면 만들 수 없다
        if (spec == null)
        {
            throw new ArgumentNullException(nameof(spec));
        }

        // 기획 값이 말이 되는지 확인한다(NaN도 걸리도록 부정형으로 비교한다)
        if (!(spec.BaseCost > 0))
        {
            throw new ArgumentException($"[{spec.Type}] 기본 비용(BaseCost)은 0보다 커야 합니다: {spec.BaseCost}", nameof(spec));
        }

        if (!(spec.CostGrowthRate > 1))
        {
            throw new ArgumentException($"[{spec.Type}] 비용 증가율(CostGrowthRate)은 1보다 커야 합니다: {spec.CostGrowthRate}", nameof(spec));
        }

        if (!(spec.EffectPerLevel > 0))
        {
            throw new ArgumentException($"[{spec.Type}] 레벨당 효과(EffectPerLevel)는 0보다 커야 합니다: {spec.EffectPerLevel}", nameof(spec));
        }

        if (spec.MaxLevel <= 0)
        {
            throw new ArgumentException($"[{spec.Type}] 최대 레벨(MaxLevel)은 0보다 커야 합니다: {spec.MaxLevel}", nameof(spec));
        }

        // 레벨은 0부터 최대 레벨까지만 허용한다
        if (level < 0 || level > spec.MaxLevel)
        {
            throw new ArgumentOutOfRangeException(nameof(level), level, $"[{spec.Type}] 레벨은 0부터 최대 레벨({spec.MaxLevel})까지여야 합니다.");
        }

        _spec = spec;
        _level = level;
    }

    public bool TryLevelUp()
    {
        // 최대 레벨이면 올리지 않는다
        if (IsMaxLevel) return false;

        // 레벨을 하나 올린다
        _level++;
        return true;
    }

    public bool Equals(Upgrade other)
    {
        // 같은 종류면 같은 업그레이드다
        return other != null && Type == other.Type;
    }

    public override bool Equals(object obj)
    {
        // Upgrade일 때만 종류로 비교한다
        return obj is Upgrade other && Equals(other);
    }

    public override int GetHashCode()
    {
        // 종류로 해시를 만든다
        return Type.GetHashCode();
    }
}
