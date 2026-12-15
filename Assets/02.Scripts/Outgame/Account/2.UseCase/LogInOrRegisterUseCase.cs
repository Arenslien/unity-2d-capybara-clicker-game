using System;
using Cysharp.Threading.Tasks;

// 처음 보는 이메일이면 가입시키고, 이미 가입된 이메일이면 로그인시키는 유스케이스.
public class LogInOrRegisterUseCase
{
    public bool CanExecute()
    {
        // 이미 로그인한 상태면 다시 하지 않는다
        return !AccountManager.Instance.IsSignedIn;
    }

    public async UniTask<AuthResult> Execute(string email, string password)
    {
        // 실행 전에 할 수 있는지 다시 확인한다
        if (!CanExecute())
        {
            throw new InvalidOperationException("이미 로그인한 상태입니다.");
        }

        // 입력한 이메일과 비밀번호로 계정을 만든다
        Account account = new Account(email, password);

        // 먼저 가입을 시도한다
        AuthResult result = await AccountManager.Instance.Register(account);

        // 이미 가입된 이메일이면 로그인으로 넘어간다
        if (result.FailReason == AuthFailReason.EmailAlreadyExists)
        {
            result = await AccountManager.Instance.LogIn(account);
        }

        // 가입 또는 로그인 결과를 돌려준다
        return result;
    }
}