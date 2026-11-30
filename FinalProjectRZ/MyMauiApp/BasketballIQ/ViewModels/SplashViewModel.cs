using BasketballIQ.Helpers;
using BasketballIQ.Services;

namespace BasketballIQ.ViewModels;

public class SplashViewModel : BaseViewModel
{
    private readonly SessionService _session;

    public string AppName => "Basketball IQ";
    public string Slogan => "Know the Rules. Master the Game";

    public SplashViewModel(SessionService session)
    {
        _session = session;
        Title = "פתיחה";
    }

    public async Task StartAsync()
    {
        await Task.Delay(2500);
        var route = _session.TryRestore() ? Routes.Home : Routes.Login;
        await Shell.Current.GoToAsync("//" + route);
    }
}