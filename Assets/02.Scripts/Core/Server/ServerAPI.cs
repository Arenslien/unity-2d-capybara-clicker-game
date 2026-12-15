// 게임 API 서버에 요청을 보내고 응답(ServerResponse)를 반환받는 정적 클래스

using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public static class ServerAPI
{
    private const string BaseURL = "http://127.0.0.1:8000";

    public static async UniTask<ServerResponse> Get(string path)
    {
        // 1. 주소 + 경로 => 최종 주소
        string finalURL = BaseURL + path;

        // 2. GET 요청 생성
        using (UnityWebRequest request = UnityWebRequest.Get(finalURL))
        {
            // 3. GET 요청 전송
            try
            {
                await request.SendWebRequest();
            }
            catch (UnityWebRequestException exception)
            {
                Debug.LogError($"[ServerAPI] - 서버 요청 실패({path}, {request.error})");
            }

            return new ServerResponse(request.responseCode, request.downloadHandler.text);
        }
    }

    public static UniTask<ServerResponse> Get(string path, Dictionary<string, string> parameters)
    {
        foreach (var pair in parameters)
        {
            string separator = path.Contains("?") ? "&" : "?";
            string key = UnityWebRequest.EscapeURL(pair.Key);
            string value = UnityWebRequest.EscapeURL(pair.Value);
            path += $"{separator}{key}={value}";
        }

        return Get(path);
    }

    public static async UniTask<ServerResponse> Post(string path, string json)
    {
        using (UnityWebRequest request = UnityWebRequest.Post(BaseURL + path, json, "application/json"))
        {
            try
            {
                await request.SendWebRequest();
            }
            catch (UnityWebRequestException exception)
            {
                Debug.LogError($"서버 요청 실패: {path}, {exception}");
            }

            return new ServerResponse(request.responseCode, request.downloadHandler.text);
        }
    }
}