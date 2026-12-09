using System;
using UnityEngine;

// 룰렛 한 칸의 기획 값(재화 종류, 개수, 가중치). Inspector에서 채우고 코드에서는 읽기만 한다.
[Serializable]
public class RouletteSlotSpec
{
    [SerializeField] private CurrencyType _currencyType;
    [SerializeField] private int _amount;
    [SerializeField] private int _weight;

    public CurrencyType CurrencyType => _currencyType;

    public int Amount => _amount;

    public int Weight => _weight;

    public RouletteSlotSpec()
    {
        // Unity 직렬화와 Inspector의 줄 추가에서 쓰는 빈 생성자다
    }

    public RouletteSlotSpec(CurrencyType currencyType, int amount, int weight)
    {
        // 값은 검사하지 않고 그대로 담는다(검사는 RouletteManager가 맡는다)
        _currencyType = currencyType;
        _amount = amount;
        _weight = weight;
    }

    public Currency ToReward()
    {
        // 칸의 재화 종류와 개수를 재화 값으로 바꾼다
        return new Currency(_currencyType, _amount);
    }
}
