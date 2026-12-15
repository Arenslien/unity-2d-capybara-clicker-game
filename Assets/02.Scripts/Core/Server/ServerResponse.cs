using UnityEngine;

// 게임 API 서버가 돌려주는 상태 코드와 본문(데이터)을 담는 클래스
public class ServerResponse : MonoBehaviour
{
    public long StatusCode { get; }
    public string Body { get; }

    public bool IsSuccess => StatusCode >= 200 && StatusCode < 300;

    public ServerResponse(long statusCode, string body)
    {
        StatusCode = statusCode;
        Body = body;
    }
}