public interface IAuthService
{
    // 인증 서비스가 결국 하는 것은 : 로그인/로그아웃, 회원가입
    AuthResult Login(Account account);      // 로그인

    AuthResult Register(Account account);   // 회원가입

    void LogOut();                          // 로그아웃
}