using System.Windows.Input;
using BasketballIQ.Helpers;
using BasketballIQ.Models;

namespace BasketballIQ.ViewModels;

public class GuestHomeViewModel : BaseViewModel
{
    private string _userName = string.Empty;

    public GuestHomeViewModel()
    {
        Title = "ראשי";
        NavigateToRulesCommand = new Command(async () => await Shell.Current.GoToAsync("//" + Routes.Rules));
        NavigateToVideosCommand = new Command(async () => await Shell.Current.GoToAsync("//" + Routes.Videos));
    }

    public string UserName
    {
        get => _userName;
        private set
        {
            if (SetProperty(ref _userName, value))
                OnPropertyChanged(nameof(Greeting));
        }
    }

    public string Greeting => $"שלום, {UserName} 👋";

    public ICommand NavigateToRulesCommand { get; }
    public ICommand NavigateToVideosCommand { get; }

    public void Refresh()
    {
        UserName = AppSession.CurrentUser?.Username ?? string.Empty;
    }
}