using BasketballIQ.Models;

namespace BasketballIQ.Helpers;

public static class Access
{
    public static bool IsAllowed(string route) => route switch
    {
        Routes.Login or Routes.Register or Routes.GuestRegister => AppSession.IsGuest,
        Routes.Rules or Routes.Videos => true,
        Routes.GuestHome => AppSession.IsVisitor,
        Routes.Home => AppSession.CanUseLearning,
        Routes.Profile => AppSession.IsMember,
        Routes.PracticeTopics or Routes.Practice or Routes.Explanation
            or Routes.Tests or Routes.Test or Routes.Results or Routes.Progress
            => AppSession.CanUseLearning,
        Routes.AdminUsers or Routes.EditUser => AppSession.IsAdmin,
        _ => true
    };

    public static bool IsDenied(string location)
    {
        var parts = location.Split(new[] { '/', '?', '&', '=' }, StringSplitOptions.RemoveEmptyEntries);
        return parts.Any(part => !IsAllowed(part));
    }

    public static string FallbackRoute =>
        AppSession.CanUseLearning ? "//" + Routes.Home
        : AppSession.IsVisitor ? "//" + Routes.GuestHome
        : "//" + Routes.Login;
}