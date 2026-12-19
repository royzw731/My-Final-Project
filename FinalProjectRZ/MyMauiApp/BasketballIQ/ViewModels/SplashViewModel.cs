using BasketballIQ.Helpers;

namespace BasketballIQ.ViewModels;

public class SplashViewModel : BaseViewModel
{
    public string AppName => "Basketball IQ";
    public string Slogan => "Know the Rules. Master the Game";

    public SplashViewModel()
    {
        Title = "פתיחה";
    }

    public async Task StartAsync()
    {
        await Task.Delay(2500);

      
        await Shell.Current.GoToAsync("//" + Routes.Login);
    }
}