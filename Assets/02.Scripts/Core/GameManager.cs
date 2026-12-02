using System;
using UnityEngine;

// 클릭 파워·자동 파워와 골드·젬 같은 게임 전역 값을 들고 있는 매니저
public class GameManager : SingletonBehaviour<GameManager>
{
    [SerializeField] private double _clickPower = 1f;
    [SerializeField] private double _autoPower = 1f;

    private double _gold;
    private double _gem;

    // 골드나 젬이 바뀌면 알린다
    public event Action OnCurrencyChanged;

    public double Gold => _gold;
    public double Gem => _gem;

    // 규칙 1. 매니저는 UI를 모른다.

    public double ClickPower => _clickPower;
    public double AutoPower => _autoPower;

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