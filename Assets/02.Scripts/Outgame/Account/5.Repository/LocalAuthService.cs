// using System;
// using System.Security.Cryptography;
// using System.Text;
// using UnityEngine;
// using Cysharp.Threading.Tasks;
//
// // 계정을 이 기기의 PlayerPrefs에 저장해 회원가입·로그인·로그아웃을 처리하는 인증 서비스
// public class LocalAuthService : IAuthService
// {
//     private const string PasswordKeyPrefix = "Auth_Password_";
//     private const string LoggedInEmailKey = "Auth_LoggedInEmail";
//
//     public UniTask<AuthResult> LogIn(Account account)
//     {
//         // 가입된 이메일인지 확인한다
//         string passwordKey = PasswordKeyPrefix + account.Email;
//         if (!PlayerPrefs.HasKey(passwordKey))
//         {
//             return new AuthResult(false, AuthFailReason.AccountNotFound);
//         }
//
//         // 저장된 비밀번호 해시와 입력한 비밀번호의 해시를 비교한다
//         string savedHash = PlayerPrefs.GetString(passwordKey);
//         if (savedHash != HashPassword(account))
//         {
//             return new AuthResult(false, AuthFailReason.WrongPassword);
//         }
//
//         // 로그인한 이메일을 기억한다
//         PlayerPrefs.SetString(LoggedInEmailKey, account.Email);
//         PlayerPrefs.Save();
//         return new AuthResult(true, null);
//     }
//
//     public AuthResult Register(Account account)
//     {
//         // 이미 가입된 이메일이면 막는다
//         string passwordKey = PasswordKeyPrefix + account.Email;
//         if (PlayerPrefs.HasKey(passwordKey))
//         {
//             return new AuthResult(false, AuthFailReason.EmailAlreadyExists);
//         }
//
//         // 비밀번호는 원문 대신 해시로 저장한다
//         PlayerPrefs.SetString(passwordKey, HashPassword(account));
//         PlayerPrefs.Save();
//         return new AuthResult(true, null);
//     }
//
//     public void LogOut()
//     {
//         // 기억해 둔 로그인 이메일을 지운다
//         PlayerPrefs.DeleteKey(LoggedInEmailKey);
//         PlayerPrefs.Save();
//     }
//
//     private static string HashPassword(Account account)
//     {
//         // 같은 비밀번호라도 계정마다 다른 해시가 나오도록 이메일을 섞어 SHA-256으로 만든다
//         using (SHA256 sha256 = SHA256.Create())
//         {
//             byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(account.Email + ":" + account.Password));
//             return Convert.ToBase64String(bytes);
//         }
//     }
// }

