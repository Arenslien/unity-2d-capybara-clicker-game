using UnityEngine;

public class RewardRequestTest : MonoBehaviour
{
    [SerializeField] private string _path = "/tables/attendance_reward";

    private async void Start()
    {
        ServerResponse response = await ServerAPI.Get(_path);

        if (!response.IsSuccess)
        {
            Debug.Log($"[RewardRequestTest] - 요청 실패({response})");
            return;
        }

        string json = response.Body;

        var table = JsonUtility.FromJson<AtteendanceRewardTableDTO>(json);

        foreach (AttendanceRewardDTO reward in table.rewards)
        {
            Debug.Log($"[{reward.day}일차 보상] - {reward.type} {reward.amount}");
        }
    }
}