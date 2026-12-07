public interface IAuthService
{
    // 인증 서비스가 결국 하는 것은 : 로그인/로그아웃, 회원가입
    AuthResult SignIn(Account account);   // 로그인

    AuthResult SignUp(Account account);   // 회원가입

    void SignOut();                 // 로그아웃
}