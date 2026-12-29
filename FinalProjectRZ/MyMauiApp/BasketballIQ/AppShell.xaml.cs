using BasketballIQ.Helpers;
using BasketballIQ.ViewModels;
using BasketballIQ.Views;

namespace BasketballIQ;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        BindingContext = new AppShellViewModel();

        Routing.RegisterRoute(Routes.GuestRegister, typeof(GuestRegisterPage));
        Routing.RegisterRoute(Routes.Practice, typeof(PracticePage));
        Routing.RegisterRoute(Routes.Explanation, typeof(ExplanationPage));
        Routing.RegisterRoute(Routes.Test, typeof(TestPage));
        Routing.RegisterRoute(Routes.Results, typeof(ResultsPage));
        Routing.RegisterRoute(Routes.EditUser, typeof(EditUserPage));

        Navigating += OnShellNavigating;
    }

    private void OnShellNavigating(object? sender, ShellNavigatingEventArgs e)
    {
        if (!Access.IsDenied(e.Target.Location.OriginalString))
            return;

        e.Cancel();
        Dispatcher.Dispatch(async () => await GoToAsync(Access.FallbackRoute));
    }
}