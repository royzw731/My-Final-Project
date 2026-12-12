namespace BasketballIQ.Models;

/// <summary>מצב האפליקציה בזיכרון: מי המשתמש המחובר כרגע. לא נשמר בטבלה.</summary>
public static class AppSession
{
    /// <summary>המשתמש המחובר, או null כשאין (אורח).</summary>
    public static User? CurrentUser { get; set; }

    public static bool IsLoggedIn => CurrentUser != null;
    public static bool IsAdmin => CurrentUser != null && CurrentUser.Role == UserRoles.Admin;
    public static string CurrentRole => CurrentUser?.Role ?? UserRoles.Guest;
}