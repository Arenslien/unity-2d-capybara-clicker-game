using System;

public class CurrencyManager : SingletonBehaviour<CurrencyManager>
{
    private readonly double[] _balances = new double[(int)CurrencyType.Count];
    public double Get(CurrencyType type) => _balances[(int)type];

    // 골드나 젬이 바뀌면 알린다
    public event Action OnCurrencyChanged;

    public void Add(CurrencyType type, double amount)
    {
        // 음수는 무시한다
        if (amount < 0) return;

        // 더하고 알린다
        _balances[(int)type] += amount;
        OnCurrencyChanged?.Invoke();
    }

    public void TrySpend(CurrencyType type, double amount)
    {
        // 음수이거나 부족하면 쓰지 않는다
        if (amount < 0 || _balances[(int)type] < amount) return;

        // 빼고 알린다
        _balances[(int)type] -= amount;
        OnCurrencyChanged?.Invoke();
    }
}