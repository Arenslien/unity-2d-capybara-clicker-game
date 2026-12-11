using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class UI_Calculator : MonoBehaviour
{
    [SerializeField] private string _baseUrl = "http://127.0.0.1:8000";

    // UI
    [SerializeField] private TextMeshProUGUI _resultText;
    [SerializeField] private TMP_InputField _numberInputField1;
    [SerializeField] private TMP_InputField _numberInputField2;
    [SerializeField] private Button _addButton;
    [SerializeField] private Button _subButton;
    [SerializeField] private Button _mulButton;
    [SerializeField] private Button _divButton;

    private void Start()
    {
        _addButton.onClick.AddListener(() => StartCoroutine(GetCalculationResult(Operator.Add)));
        _subButton.onClick.AddListener(() => StartCoroutine(GetCalculationResult(Operator.Sub)));
        _mulButton.onClick.AddListener(() => StartCoroutine(GetCalculationResult(Operator.Mul)));
        _divButton.onClick.AddListener(() => StartCoroutine(GetCalculationResult(Operator.Div)));
    }

    private IEnumerator GetCalculationResult(Operator op)
    {
        string oper = op.ToString().ToLower();
        if (float.TryParse(_numberInputField1.text, out float number1) == false ||
            float.TryParse(_numberInputField2.text, out float number2) == false)
        {
            Debug.LogError($"올바른 숫자 형식이 아닙니다.");
            yield break;
        }

        string url = $"{_baseUrl}/calculate/{oper}?number1={number1}&number2={number2}";

        UnityWebRequest request = UnityWebRequest.Get(url);

        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"[Error - {request.responseCode}] : {request.downloadHandler.text}");
            yield break;
        }

        _resultText.text = request.downloadHandler.text;
    }
}