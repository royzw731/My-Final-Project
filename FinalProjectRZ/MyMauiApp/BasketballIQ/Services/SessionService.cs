using BasketballIQ.Models;

namespace BasketballIQ.Services;

public class SessionService
{
    private const string Key = "current_username";
    private readonly UserService _users;

    public SessionService(UserService users) => _users = users;

    public UserAccount? CurrentUser { get; private set; }

    public void SignIn(UserAccount user)
    {
        CurrentUser = user;
        Preferences.Default.Set(Key, user.Username);
    }

    public void SignOut()
    {
        CurrentUser = null;
        Preferences.Default.Remove(Key);
    }

    public bool TryRestore()
    {
        var name = Preferences.Default.Get(Key, string.Empty);
        if (string.IsNullOrEmpty(name)) return false;

        var user = _users.FindByUsername(name);
        if (user is null)
        {
            SignOut();
            return false;
        }

        CurrentUser = user;
        return true;
    }
}