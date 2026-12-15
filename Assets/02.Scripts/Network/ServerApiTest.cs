using System.Collections.Generic;
using UnityEngine;

public class ServerApiTest : MonoBehaviour
{
    private async void Start()
    {
        string calculatePath = "/calculate/add";
        string tableRewardPath = "/tables/attendance_reward";

        var parameters = new Dictionary<string, string>
        {
            { "number1", "2" },
            { "number2", "3" }
        };

        ServerResponse response1 = await ServerAPI.Get(calculatePath, parameters);
        if (response1.IsSuccess)
        {
            Debug.Log($"덧셈 결과: 2 + 3 = {CalculateJsonToString(response1.Body)}");
        }

        ServerResponse response2 = await ServerAPI.Get(tableRewardPath);
        if (!response2.IsSuccess)
        {
            Debug.LogWarning($"출석 보상 테이블을 불러오지 못했습니다.");
        }

        AttendanceRewardTableDTO table = JsonUtility.FromJson<AttendanceRewardTableDTO>(response2.Body);

        double gem = 0;

        foreach (AttendanceRewardDTO reward in table.rewards)
        {
            if (reward.type == "Gem")
            {
                gem += reward.amount;
            }
        }

        Debug.Log($"출석 보상 테이블 불러오기 완료. 7일 동안 받는 젬: {gem}");
    }

    private string CalculateJsonToString(string body)
    {
        CalculateResult calculateResult = JsonUtility.FromJson<CalculateResult>(body);

        return calculateResult.result.ToString();
    }
}