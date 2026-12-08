using System;
using UnityEngine;

// 출석 보상 테이블을 받아 검사하고, 일차별 보상을 내놓는 매니저.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    private AttendanceRewards _rewards;

    protected override void Awake()
    {
        base.Awake();

        // 테이블이 연결되지 않았으면 시작할 수 없다
        if (_rewardTable == null)
        {
            throw new InvalidOperationException($"{nameof(AttendanceManager)}에 {nameof(AttendanceRewardTableSO)}가 연결되지 않았습니다.");
        }

        // 테이블을 검사해 보상 목록을 만든다(틀리면 AttendanceRewards가 이유를 담아 예외를 던진다)
        _rewards = new AttendanceRewards(_rewardTable.Rewards);
    }

    public Currency GetReward(int day)
    {
        // 일차별 보상을 보상 목록에서 꺼낸다
        return _rewards.GetReward(day);
    }
}
