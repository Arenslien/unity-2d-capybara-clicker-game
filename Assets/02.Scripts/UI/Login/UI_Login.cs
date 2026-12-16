using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 이메일·비밀번호 입력을 명세로 검사해 로그인 버튼을 켜고 끄며, 로그인에 성공하면 로딩 화면을 보이며 게임 씬을 여는 로그인 화면 UI
public class UI_Login : MonoBehaviour
{
    [SerializeField] private TMP_InputField _emailInput;
    [SerializeField] private TMP_InputField _passwordInput;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Button _loginButton;

    [SerializeField] private GameObject _loginPanel;
    [SerializeField] private GameObject _loadingPanel;
    [SerializeField] private Slider _progressSlider;
    [SerializeField] private TextMeshProUGUI _progressText;

    private const string GameSceneName = "GameScene";

    // 씬 불러오기는 0.9에서 멈추고 활성화를 기다리므로 이 값을 100%로 본다
    private const float LoadCompleteProgress = 0.9f;

    private bool _isLoading;

    private readonly LogInOrRegisterUseCase _logInOrRegisterUseCase = new LogInOrRegisterUseCase();
    private readonly EmailSpecification _emailSpec = new EmailSpecification();
    private readonly PasswordSpecification _passwordSpec = new PasswordSpecification();

    private void Start()
    {
        // 처음에는 안내 글을 비워 둔다
        _messageText.text = string.Empty;

        // 처음에는 로그인 화면만 보이고 로딩 화면은 숨긴다
        _loginPanel.SetActive(true);
        _loadingPanel.SetActive(false);

        // 로그인 버튼 클릭과 두 칸의 입력 변경을 연결한다
        _loginButton.onClick.AddListener(OnLoginButtonClicked);
        _emailInput.onValueChanged.AddListener(OnInputChanged);
        _passwordInput.onValueChanged.AddListener(OnInputChanged);

        // 처음 입력값으로 버튼 상태를 맞춘다
        OnInputChanged(string.Empty);
    }

    private void OnDestroy()
    {
        // 버튼 클릭과 입력 변경 연결을 해제한다
        _loginButton.onClick.RemoveListener(OnLoginButtonClicked);
        _emailInput.onValueChanged.RemoveListener(OnInputChanged);
        _passwordInput.onValueChanged.RemoveListener(OnInputChanged);
    }

    private void OnInputChanged(string _)
    {
        // 두 칸의 글자를 각각 명세로 검사한다
        string email = _emailInput.text;
        string password = _passwordInput.text;
        bool isEmailValid = _emailSpec.IsSatisfiedBy(email);
        bool isPasswordValid = _passwordSpec.IsSatisfiedBy(password);

        // 입력한 칸이 틀렸으면 그 이유를, 아니면 빈 글을 보여 준다. 아직 비어 있는 칸은 탓하지 않는다
        if (!isEmailValid && email.Length > 0)
        {
            _messageText.text = _emailSpec.ErrorMessage;
        }
        else if (!isPasswordValid && password.Length > 0)
        {
            _messageText.text = _passwordSpec.ErrorMessage;
        }
        else
        {
            _messageText.text = string.Empty;
        }

        // 둘 다 맞고 불러오는 중이 아닐 때만 로그인 버튼을 켠다
        _loginButton.interactable = isEmailValid && isPasswordValid && !_isLoading;
    }

    private async void OnLoginButtonClicked()
    {
        // 게임 씬을 불러오는 중이면 다시 불러오지 않는다
        if (_isLoading)
        {
            return;
        }

        // 이미 로그인한 상태면 안내만 한다
        if (!_logInOrRegisterUseCase.CanExecute())
        {
            _messageText.text = "이미 로그인되어 있습니다.";
            return;
        }

        // 두 칸의 글자를 유스케이스에 넘겨 가입 또는 로그인한다
        string email = _emailInput.text;
        AuthResult result = await _logInOrRegisterUseCase.Execute(email, _passwordInput.text);

        // 성공하면 Console에 남기고 로딩 화면을 보이며 게임 씬을 불러온다
        if (result.IsSuccess)
        {
            Debug.Log($"로그인 성공! {AccountManager.Instance.Email}");
            StartCoroutine(LoadGameScene());
            return;
        }

        // 실패하면 이유를 한국어로 보여 준다
        _messageText.text = ToFailMessage(result.FailReason);
    }

    private IEnumerator LoadGameScene()
    {
        // 불러오는 중으로 표시하고 버튼을 막아 두 번 불러오지 않게 한다
        _isLoading = true;
        _loginButton.interactable = false;

        // 로그인 화면을 끄고 로딩 화면을 켠다
        _loginPanel.SetActive(false);
        _loadingPanel.SetActive(true);
        ShowProgress(0f);

        // 게임 씬을 비동기로 불러오되, 진행률을 끝까지 보인 뒤 넘어가도록 활성화를 미룬다
        AsyncOperation operation = SceneManager.LoadSceneAsync(GameSceneName);
        operation.allowSceneActivation = false;

        // 불러오는 동안 매 프레임 진행률을 슬라이더와 글자로 보인다
        while (operation.progress < LoadCompleteProgress)
        {
            ShowProgress(operation.progress / LoadCompleteProgress);
            yield return null;
        }

        // 다 불러왔으면 100%를 보이고 게임 씬으로 넘어간다
        ShowProgress(1f);
        operation.allowSceneActivation = true;
    }

    private void ShowProgress(float progress)
    {
        // 진행률을 슬라이더 값과 「72%」 같은 글자로 보인다
        _progressSlider.value = progress;
        _progressText.text = $"{Mathf.RoundToInt(progress * 100f)}%";
    }

    private static string ToFailMessage(AuthFailReason? failReason)
    {
        // 실패 이유를 한국어 안내 글로 바꾼다
        switch (failReason)
        {
            case AuthFailReason.AccountNotFound:
                return "가입되지 않은 이메일입니다.";
            case AuthFailReason.WrongPassword:
                return "비밀번호가 틀렸습니다.";
            case AuthFailReason.EmailAlreadyExists:
                return "이미 가입된 이메일입니다.";
            case AuthFailReason.PlayerDataLoadFailed:
                return "플레이어 데이터를 불러오지 못했습니다.";
            default:
                return "로그인에 실패했습니다.";
        }
    }
}