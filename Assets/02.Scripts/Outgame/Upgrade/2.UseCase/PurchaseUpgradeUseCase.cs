using UnityEngine;

public class PurchaseUpgradeUseCase
{
    public bool CanExecute(UpgradeType type)
    {
        IReadOnlyUpgrade upgrade = UpgradeManager.Instance.Get(type);

        if (upgrade.IsMaxLevel) return false;

        Currency cost = upgrade.Cost;

        return CurrencyManager.Instance.Get(cost.Type) >= cost;
    }

    public bool Execute(UpgradeType type)
    {
        if (!CanExecute(type)) return false;

        Currency cost = UpgradeManager.Instance.Get(type).Cost;

        if (!CurrencyManager.Instance.TrySpend(cost)) return false;

        return UpgradeManager.Instance.TryLevelUp(type);
    }
}