namespace BasketballIQ.Models;

public static class AppSession
{
    public static User? CurrentUser { get; private set; }
    public static User? SelectedUser { get; private set; }

    public static event EventHandler? SessionChanged;

    public static bool IsLoggedIn => CurrentUser is not null;
    public static bool IsGuest => CurrentUser is null;
    public static bool IsRegistered => CurrentUser?.Role == UserRoles.Registered;
    public static bool IsAdmin => CurrentUser?.Role == UserRoles.Admin;
    public static bool IsVisitor => CurrentUser?.Role == UserRoles.Guest;
    public static bool IsMember => CurrentUser is not null && CurrentUser.Role != UserRoles.Guest;
    public static bool CanUseLearning => IsMember;
    public static string CurrentRole => CurrentUser?.Role ?? UserRoles.Guest;

    public static void SignIn(User user)
    {
        CurrentUser = user;
        SelectedUser = null;
        SessionChanged?.Invoke(null, EventArgs.Empty);
    }

    public static void SignOut()
    {
        CurrentUser = null;
        SelectedUser = null;
        SessionChanged?.Invoke(null, EventArgs.Empty);
    }

    public static void Refresh(User user)
    {
        if (CurrentUser is null || CurrentUser.UserID != user.UserID)
            return;

        CurrentUser = user;
        SessionChanged?.Invoke(null, EventArgs.Empty);
    }

    public static void SelectUser(User user) => SelectedUser = user;

    public static void ClearSelectedUser() => SelectedUser = null;
}