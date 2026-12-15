using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using Cysharp.Threading.Tasks;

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
        if (int.TryParse(_numberInputField1.text, out int number1) == false ||
            int.TryParse(_numberInputField2.text, out int number2) == false)
        {
            Debug.LogError($"올바른 숫자 형식이 아닙니다.");
            return;
        }

        string result = await GetCalculationResult(oper, number1, number2);

        if (result == null)
        {
            _resultText.text = "Error";
            return;
        }

        CalculateResult calculateResult = JsonUtility.FromJson<CalculateResult>(result);
        _resultText.text = calculateResult.result.ToString();
    }

    private async UniTask<string> GetCalculationResult(Operator oper, int number1, int number2)
    {
        var parameters = new Dictionary<string, string>
        {
            { "number1", number1.ToString() },
            { "number2", number2.ToString() }
        };

        string op = oper.ToString().ToLower();

        ServerResponse response = await ServerAPI.Get($"/calculate/{op}", parameters);

        return response.IsSuccess ? response.Body : null;
    }
}