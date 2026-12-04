// 업그레이드의 종류, 기획 값, 레벨, 비용, 효과를 읽기만 하는 약속. 레벨은 UpgradeManager.TryLevelUp으로만 올린다.
public interface IReadOnlyUpgrade
{
    UpgradeType Type { get; }

    UpgradeSpec Spec { get; }

    int Level { get; }

    bool IsMaxLevel { get; }

    Currency Cost { get; }

    double Effect { get; }
}
