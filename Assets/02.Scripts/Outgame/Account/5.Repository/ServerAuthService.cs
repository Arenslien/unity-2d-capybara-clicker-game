using System;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;
using Cysharp.Threading.Tasks;

// 계정을 이 기기의 PlayerPrefs에 저장해 회원가입·로그인·로그아웃을 처리하는 인증 서비스
public class ServerAuthService : IAuthService
{
    [SerializeField] private string _registerPath = "/auth/register";
    [SerializeField] private string _loginPath = "/auth/login";

    public async UniTask<AuthResult> Register(Account account)
    {
        // 1. 이메일 POST 요청
        AccountRequest request = new AccountRequest(account.Email, account.Password);
        ServerResponse response = await ServerAPI.Post(_registerPath, JsonUtility.ToJson(request));

        // 2. 결과값 체크
        if (response.StatusCode == 400)
        {
            return new AuthResult(false, AuthFailReason.EmailAlreadyExists);
        }

        if (!response.IsSuccess)
        {
            return new AuthResult(false, null);
        }

        return new AuthResult(true, null);
    }

    public async UniTask<AuthResult> LogIn(Account account)
    {
        AccountRequest request = new AccountRequest(account.Email, account.Password);
        ServerResponse response = await ServerAPI.Post(_loginPath, JsonUtility.ToJson(request));

        if (response.StatusCode == 401)
        {
            return new AuthResult(false, AuthFailReason.AccountNotFound);
        }

        return !response.IsSuccess
            ? new AuthResult(false, null)
            : new AuthResult(true, null);
    }

    public void LogOut()
    {
    }

    private static string HashPassword(Account account)
    {
        // 같은 비밀번호라도 계정마다 다른 해시가 나오도록 이메일을 섞어 SHA-256으로 만든다
        using (SHA256 sha256 = SHA256.Create())
        {
            byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(account.Email + ":" + account.Password));
            return Convert.ToBase64String(bytes);
        }
    }
}