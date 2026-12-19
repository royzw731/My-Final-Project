using BasketballIQ.Helpers;
using BasketballIQ.Models;

namespace BasketballIQ;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
    }

    private async void OnLogoutClicked(object? sender, EventArgs e)
    {
   
        AppSession.CurrentUser = null;

        Shell.Current.FlyoutIsPresented = false;
        await Shell.Current.GoToAsync("//" + Routes.Login);
    }
}