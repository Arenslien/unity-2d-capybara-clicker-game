using Cysharp.Threading.Tasks;

// 골드를 쓰고 업그레이드 레벨을 올린 뒤, 두 변경을 한 번에 서버로 보내는 유스케이스.
public class PurchaseUpgradeUseCase
{
    public bool CanExecute(UpgradeType type)
    {
        // 최대 레벨이면 살 수 없다
        IReadOnlyUpgrade upgrade = UpgradeManager.Instance.Get(type);

        if (upgrade.IsMaxLevel) return false;

        // 비용만큼 재화가 있는지 본다
        Currency cost = upgrade.Cost;

        return CurrencyManager.Instance.Get(cost.Type) >= cost;
    }

    public bool Execute(UpgradeType type)
    {
        // 실행 전에 할 수 있는지 다시 확인한다
        if (!CanExecute(type)) return false;

        // 골드를 쓰고 레벨을 올린다. 둘 다 캐시에만 적힌다
        Currency cost = UpgradeManager.Instance.Get(type).Cost;

        if (!CurrencyManager.Instance.TrySpend(cost)) return false;

        if (!UpgradeManager.Instance.TryLevelUp(type)) return false;

        // 두 변경이 다 끝났으므로 한 번에 서버로 보낸다
        PlayerDataManager.Instance.SaveNowAsync().Forget();
        return true;
    }
}
