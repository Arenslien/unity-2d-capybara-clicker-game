using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public class TextRequestTest : MonoBehaviour
{
    [SerializeField] private string _url = "";

    private void Start()
    {
        StartCoroutine(GetText());
    }

    private IEnumerator GetText()
    {
        UnityWebRequest request = UnityWebRequest.Get(_url);

        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"에러: {request.result} / {request.error}");
            yield break;
        }

        Debug.Log($"받은 응답 : {request.downloadHandler.text}");
    }
}