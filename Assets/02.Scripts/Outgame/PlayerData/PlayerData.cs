using System.Collections.Generic;

public class PlayerData
{
    public Dictionary<CurrencyType, double> currencies = new();
    public Dictionary<UpgradeType, int> upgrades = new();
}