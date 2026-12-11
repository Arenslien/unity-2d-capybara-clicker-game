using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

public enum Operator
{
    Add,
    Sub,
    Mul,
    Div
}

public class CalculateTest : MonoBehaviour
{
    [SerializeField] private string _baseUrl = "http://127.0.0.1:8000";
    [SerializeField] private Operator _operator;
    [SerializeField] private float _number1 = 5;
    [SerializeField] private float _number2 = 2;

    private void Start()
    {
        StartCoroutine(GetCalculationResult());
    }

    private IEnumerator GetCalculationResult()
    {
        string oper = _operator.ToString().ToLower();
        string url = $"{_baseUrl}/calculate/{oper}?number1={_number1}&number2={_number2}";

        UnityWebRequest request = UnityWebRequest.Get(url);

        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"[Error - {request.responseCode}]: {request.downloadHandler.text}");
            yield break;
        }

        Debug.Log($"결과: {request.downloadHandler.text}");
    }
}