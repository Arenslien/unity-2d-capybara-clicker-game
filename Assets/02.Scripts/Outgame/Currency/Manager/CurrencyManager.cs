using System;

public class CurrencyManager : SingletonBehaviour<CurrencyManager>
{
    private double _gold;
    private double _gem;

    // 골드나 젬이 바뀌면 알린다
    public event Action OnCurrencyChanged;

    public double Gold => _gold;
    public double Gem => _gem;

    public void AddGold(double amount)
    {
        // 음수는 무시한다
        if (amount < 0) return;

        // 더하고 알린다
        _gold += amount;
        OnCurrencyChanged?.Invoke();
    }

    public void AddGem(double amount)
    {
        // 음수는 무시한다
        if (amount < 0) return;

        // 더하고 알린다
        _gem += amount;
        OnCurrencyChanged?.Invoke();
    }

    public void TrySpendGold(double amount)
    {
        // 음수이거나 부족하면 쓰지 않는다
        if (amount < 0 || _gold < amount) return;

        // 빼고 알린다
        _gold -= amount;
        OnCurrencyChanged?.Invoke();
    }

    public bool TrySpendGem(double amount)
    {
        // 음수이거나 부족하면 쓰지 않는다
        if (amount < 0 || _gem < amount) return false;

        // 빼고 알린다
        _gem -= amount;
        OnCurrencyChanged?.Invoke();
        return true;
    }
}