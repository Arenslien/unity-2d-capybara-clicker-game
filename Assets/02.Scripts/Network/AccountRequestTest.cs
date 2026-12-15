using UnityEngine;

public class AccountRequestTest : MonoBehaviour
{
    [SerializeField] private string _path = "/auth/register";
    [SerializeField] private string _email = "test@test.com";
    [SerializeField] private string _password = "test1234";

    private async void Start()
    {
        string json = JsonUtility.ToJson(new AccountRequest(_email, _password));
        ServerResponse response = await ServerAPI.Post(_path, json);

        if (_path == "/auth/login")
        {
            Debug.Log($"로그인 응답: {response.StatusCode}");
            return;
        }

        Debug.Log($"{response.StatusCode}: {response.Body}");
    }
}