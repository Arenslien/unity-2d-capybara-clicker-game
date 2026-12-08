using System;
using UnityEngine;

// 출석 보상 테이블을 받아 검사하고, 일차별 보상을 내놓는 매니저.
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    protected override void Awake()
    {
        base.Awake();
        throw new NotImplementedException();
    }

    public Currency GetReward(int day)
    {
        throw new NotImplementedException();
    }
}
