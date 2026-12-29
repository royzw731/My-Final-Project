using System.Windows.Input;
using BasketballIQ.Helpers;
using BasketballIQ.Models;

namespace BasketballIQ.ViewModels;

public class AppShellViewModel : BaseViewModel
{
    public AppShellViewModel()
    {
        AppSession.SessionChanged += OnSessionChanged;
        LogoutCommand = new Command(async () => await LogoutAsync());
        Refresh();
    }

    public bool IsLoggedIn => AppSession.IsLoggedIn;
    public bool IsAdmin => AppSession.IsAdmin;
    public bool IsMember => AppSession.IsMember;
    public bool IsVisitor => AppSession.IsVisitor;
    public bool CanUseLearning => AppSession.CanUseLearning;

    public string StatusText => AppSession.CurrentUser is { } user
        ? $"{user.FullName} · {user.RoleDisplayName}"
        : "אורח – לא מחובר";

    public ICommand LogoutCommand { get; }

    private void OnSessionChanged(object? sender, EventArgs e) => Refresh();

    private void Refresh()
    {
        OnPropertyChanged(nameof(IsLoggedIn));
        OnPropertyChanged(nameof(IsAdmin));
        OnPropertyChanged(nameof(IsMember));
        OnPropertyChanged(nameof(IsVisitor));
        OnPropertyChanged(nameof(CanUseLearning));
        OnPropertyChanged(nameof(StatusText));
    }

    private static async Task LogoutAsync()
    {
        AppSession.SignOut();
        Shell.Current.FlyoutIsPresented = false;
        await Shell.Current.GoToAsync("//" + Routes.Login);
    }
}