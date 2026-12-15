using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;

public class UI_Calculate : MonoBehaviour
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
        _addButton.onClick.AddListener(() => OnClickOperatorButton(Operator.Add));
        _subButton.onClick.AddListener(() => OnClickOperatorButton(Operator.Sub));
        _mulButton.onClick.AddListener(() => OnClickOperatorButton(Operator.Mul));
        _divButton.onClick.AddListener(() => OnClickOperatorButton(Operator.Div));
    }

    private async void OnClickOperatorButton(Operator oper)
    {
        string result = await GetCalculationResult(oper);

        if (result == null)
        {
            _resultText.text = "Error";
            return;
        }

        CalculateResult calculateResult = JsonUtility.FromJson<CalculateResult>(result);
        _resultText.text = calculateResult.result.ToString();
    }

    private async Task<string> GetCalculationResult(Operator op)
    {
        string oper = op.ToString().ToLower();
        if (float.TryParse(_numberInputField1.text, out float number1) == false ||
            float.TryParse(_numberInputField2.text, out float number2) == false)
        {
            Debug.LogError($"올바른 숫자 형식이 아닙니다.");
            return null;
        }

        string url = $"{_baseUrl}/calculate/{oper}?number1={number1}&number2={number2}";

        UnityWebRequest request = UnityWebRequest.Get(url);

        await request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"[Error - {request.responseCode}] : {request.downloadHandler.text}");
            return null;
        }

        return request.downloadHandler.text;
    }
}