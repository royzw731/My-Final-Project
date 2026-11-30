using BasketballIQ.Helpers;
using BasketballIQ.Services;
using BasketballIQ.Views;

namespace BasketballIQ;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(Routes.Practice, typeof(PracticePage));
        Routing.RegisterRoute(Routes.Explanation, typeof(ExplanationPage));
        Routing.RegisterRoute(Routes.Test, typeof(TestPage));
        Routing.RegisterRoute(Routes.Results, typeof(ResultsPage));
    }

    private async void OnLogoutClicked(object? sender, EventArgs e)
    {
        FlyoutIsPresented = false;
        IPlatformApplication.Current?.Services.GetService<SessionService>()?.SignOut();
        await GoToAsync("//" + Routes.Login);
    }
}