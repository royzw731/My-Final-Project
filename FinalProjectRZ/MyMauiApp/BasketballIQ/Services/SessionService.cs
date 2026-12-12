using BasketballIQ.Models;

namespace BasketballIQ.Services;

/// <summary>המשתמש המחובר כרגע. נשמר גם בין הפעלות של האפליקציה עד להתנתקות.</summary>
public class SessionService
{
    private const string Key = "current_username";
    private readonly UserService _users;

    public SessionService(UserService users) => _users = users;

    /// <summary>המשתמש המחובר – נשמר ב-AppSession (זיכרון).</summary>
    public User? CurrentUser => AppSession.CurrentUser;

    public void SignIn(User user)
    {
        AppSession.CurrentUser = user;
        Preferences.Default.Set(Key, user.Username);
    }

    public void SignOut()
    {
        AppSession.CurrentUser = null;
        Preferences.Default.Remove(Key);
    }

    /// <summary>משחזר משתמש שהתחבר בהפעלה קודמת.</summary>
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

        AppSession.CurrentUser = user;
        return true;
    }
}