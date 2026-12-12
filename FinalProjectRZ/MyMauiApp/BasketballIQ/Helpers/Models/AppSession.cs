namespace BasketballIQ.Models;


public static class AppSession
{
  
    public static User? CurrentUser { get; set; }

    public static bool IsLoggedIn => CurrentUser != null;
    public static bool IsAdmin => CurrentUser != null && CurrentUser.Role == UserRoles.Admin;
    public static string CurrentRole => CurrentUser?.Role ?? UserRoles.Guest;
}