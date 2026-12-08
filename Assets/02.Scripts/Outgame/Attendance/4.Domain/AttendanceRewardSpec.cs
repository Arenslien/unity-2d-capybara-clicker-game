using System;
using UnityEngine;

// 출석 보상 한 칸의 기획 값. Inspector에서 채우고 코드에서는 읽기만 한다.
[Serializable]
public class AttendanceRewardSpec
{
    [SerializeField] private CurrencyType _currencyType;
    [SerializeField] private double _amount;

    public CurrencyType CurrencyType => _currencyType;

    public double Amount => _amount;

    public AttendanceRewardSpec()
    {
        // Unity 직렬화와 Inspector의 줄 추가에서 쓰는 빈 생성자다
    }

    public AttendanceRewardSpec(CurrencyType currencyType, double amount)
    {
        // 값은 검사하지 않고 그대로 담는다(검사는 AttendanceRewards가 맡는다)
        _currencyType = currencyType;
        _amount = amount;
    }
}
