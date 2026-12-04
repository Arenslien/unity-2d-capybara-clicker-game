using System.Globalization;
using UnityEngine;

// 재화 잔액을 PlayerPrefs에 저장하고 불러오는 저장소
public class PlayerPrefsCurrencyRepository : ICurrencyRepository
{
    private const string KeyPrefix = "Currency_";

    public void Save(Currency balance)
    {
        // PlayerPrefs는 double을 지원하지 않으므로 정밀도를 잃지 않게 문자열로 저장한다
        PlayerPrefs.SetString(KeyPrefix + balance.Type, balance.Amount.ToString("R", CultureInfo.InvariantCulture));
        PlayerPrefs.Save();
    }

    public Currency Load(CurrencyType type)
    {
        // 저장된 값이 재화로 쓸 수 있는 숫자이면 그 값을 돌려준다
        string saved = PlayerPrefs.GetString(KeyPrefix + type, string.Empty);
        if (double.TryParse(saved, NumberStyles.Float, CultureInfo.InvariantCulture, out double amount)
            && amount >= 0 && !double.IsInfinity(amount))
        {
            return new Currency(type, amount);
        }

        // 저장된 값이 없거나 잘못되었으면 0을 돌려준다
        return new Currency(type, 0);
    }
}
