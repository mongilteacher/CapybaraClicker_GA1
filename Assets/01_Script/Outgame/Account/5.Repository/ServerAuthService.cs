using Cysharp.Threading.Tasks;

public class ServerAuthService : IAuthService
{
    public UniTask<AuthResult> LogIn(Account account)
    {
        // Todo. 내 서버를 이용한 로그인
        throw new System.NotImplementedException();
    }

    public UniTask<AuthResult> Register(Account account)
    {
        // Todo. 내 서버를 이용한 회원가입
        throw new System.NotImplementedException();
    }

    public void LogOut()
    {
        return;
    }
}