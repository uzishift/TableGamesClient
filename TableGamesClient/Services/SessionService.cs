using TableGamesClient.Models;

namespace TableGamesClient.Services;

public class SessionService
{
    public event Action<UserSession>? SignedIn;

    public UserSession? CurrentUser { get; private set; }

    public void SignIn(UserSession session)
    {
        CurrentUser = session;
        SignedIn?.Invoke(session);
    }
}
