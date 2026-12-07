using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 이메일·비밀번호 입력과 로그인 버튼을 받는 로그인 화면 UI
public class UI_Login : MonoBehaviour
{
    [SerializeField] private TMP_InputField _emailInput;
    [SerializeField] private TMP_InputField _passwordInput;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Button _loginButton;

    private void Start()
    {
        // 처음에는 안내 글을 비워 둔다
        _messageText.text = string.Empty;

        // 로그인 버튼 클릭을 연결한다
        _loginButton.onClick.AddListener(OnLoginButtonClicked);
    }

    private void OnDestroy()
    {
        // 버튼 클릭 연결을 해제한다
        _loginButton.onClick.RemoveListener(OnLoginButtonClicked);
    }

    private void OnLoginButtonClicked()
    {
        // 로그인 처리는 나중에 만든다
        Debug.Log("Login!");
    }
}