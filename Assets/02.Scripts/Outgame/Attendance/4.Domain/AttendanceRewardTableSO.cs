using System.Collections.Generic;
using UnityEngine;

// 출석 1일차부터 7일차까지의 보상(AttendanceRewardSpec) 목록을 담는 테이블 에셋.
[CreateAssetMenu(fileName = "AttendanceRewardTable", menuName = "Capybara Clicker/Attendance Reward Table")]
public class AttendanceRewardTableSO : ScriptableObject
{
    [SerializeField] private List<AttendanceRewardSpec> _rewards = new List<AttendanceRewardSpec>();

    public IReadOnlyList<AttendanceRewardSpec> Rewards => _rewards;
}
