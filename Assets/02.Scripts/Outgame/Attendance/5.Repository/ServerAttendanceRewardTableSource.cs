using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// 게임 서버에서 출석 보상 테이블을 받아 AttendanceRewardSpec 목록으로 바꾸는 곳.
public class ServerAttendanceRewardTableSource : IAttendanceRewardTableSource
{
    private const string Path = "/tables/attendance_reward";

    public async Task<IReadOnlyList<AttendanceRewardSpec>> Load()
    {
        // 서버에 테이블을 요청하고, 받은 응답을 보상 목록으로 바꾼다
        ServerResponse response = await ServerAPI.Get(Path);
        return ToSpecs(response);
    }

    public static IReadOnlyList<AttendanceRewardSpec> ToSpecs(ServerResponse response)
    {
        // 실패한 응답이나 빈 본문은 쓸 수 없다
        if (response == null || !response.IsSuccess || string.IsNullOrEmpty(response.Body))
        {
            return null;
        }

        // 본문을 DTO로 읽는다(최상위가 객체가 아니면 JsonUtility가 예외를 던진다)
        AttendanceRewardTableDTO table;
        try
        {
            table = JsonUtility.FromJson<AttendanceRewardTableDTO>(response.Body);
        }
        catch (ArgumentException)
        {
            return null;
        }

        // rewards 키가 없으면 쓸 수 없다(JsonUtility는 키가 없을 때 목록을 null이 아닌 빈 목록으로 채운다)
        if (table == null || table.rewards == null || table.rewards.Count == 0)
        {
            return null;
        }

        // 줄마다 일차가 1부터 차례인지, 재화 이름이 CurrencyType에 있는지 확인하며 바꾼다
        List<AttendanceRewardSpec> specs = new List<AttendanceRewardSpec>(table.rewards.Count);
        for (int i = 0; i < table.rewards.Count; i++)
        {
            AttendanceRewardDTO reward = table.rewards[i];
            if (reward == null || reward.day != i + 1)
            {
                return null;
            }

            if (string.IsNullOrEmpty(reward.type) || !Enum.IsDefined(typeof(CurrencyType), reward.type))
            {
                return null;
            }

            CurrencyType currencyType = (CurrencyType)Enum.Parse(typeof(CurrencyType), reward.type);
            specs.Add(new AttendanceRewardSpec(currencyType, reward.amount));
        }

        return specs;
    }
}
