using System;
using System.Collections.Generic;

// 검사를 통과한 7일 출석 보상 목록을 들고, 일차별 보상을 Currency로 돌려주는 클래스.
public class AttendanceRewards
{
    private readonly IReadOnlyList<AttendanceRewardSpec> _specs;

    public AttendanceRewards(IReadOnlyList<AttendanceRewardSpec> specs)
    {
        // 보상 목록이 없으면 만들 수 없다
        if (specs == null)
        {
            throw new ArgumentNullException(nameof(specs));
        }

        // 사이클 일수만큼 줄이 있어야 한다
        if (specs.Count != Attendance.CycleDays)
        {
            throw new ArgumentException($"출석 보상 테이블은 {Attendance.CycleDays}줄이어야 합니다: {specs.Count}줄", nameof(specs));
        }

        // 줄마다 비었는지, 재화가 골드·젬인지, 금액이 0보다 큰 유한한 숫자인지 확인한다(NaN도 걸리도록 부정형으로 비교한다)
        for (int i = 0; i < specs.Count; i++)
        {
            AttendanceRewardSpec spec = specs[i];
            int day = i + 1;

            if (spec == null)
            {
                throw new ArgumentException($"[{day}일차] 보상 줄이 비어 있습니다.", nameof(specs));
            }

            if (spec.CurrencyType != CurrencyType.Gold && spec.CurrencyType != CurrencyType.Gem)
            {
                throw new ArgumentException($"[{day}일차] 재화는 골드나 젬이어야 합니다: {spec.CurrencyType}", nameof(specs));
            }

            if (!(spec.Amount > 0) || double.IsInfinity(spec.Amount))
            {
                throw new ArgumentException($"[{day}일차] 금액(Amount)은 0보다 큰 유한한 숫자여야 합니다: {spec.Amount}", nameof(specs));
            }
        }

        // 보상 목록을 담는다
        _specs = specs;
    }

    public Currency GetReward(int day)
    {
        // 일차(1부터)에 맞는 줄을 골라 재화 값으로 바꾼다
        AttendanceRewardSpec spec = _specs[day - 1];
        return new Currency(spec.CurrencyType, spec.Amount);
    }
}
