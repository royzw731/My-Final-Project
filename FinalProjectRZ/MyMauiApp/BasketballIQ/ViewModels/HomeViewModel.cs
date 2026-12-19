using System.Windows.Input;
using BasketballIQ.Helpers;

namespace BasketballIQ.ViewModels;

public class HomeViewModel : BaseViewModel
{
    private string _userName = string.Empty;
    private string _userProgress = string.Empty;
    private double _progressValue;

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
    public string UserProgress { get => _userProgress; private set => SetProperty(ref _userProgress, value); }
    public double ProgressValue { get => _progressValue; private set => SetProperty(ref _progressValue, value); }

    public ICommand NavigateToRulesCommand { get; }
    public ICommand NavigateToPracticeCommand { get; }
    public ICommand NavigateToTestsCommand { get; }
    public ICommand NavigateToProgressCommand { get; }
    public ICommand NavigateToVideosCommand { get; }

    public HomeViewModel()
    {
        Title = "ראשי";
        NavigateToRulesCommand = new Command(async () => await Shell.Current.GoToAsync("//" + Routes.Rules));
        NavigateToPracticeCommand = new Command(async () => await Shell.Current.GoToAsync("//" + Routes.PracticeTopics));
        NavigateToTestsCommand = new Command(async () => await Shell.Current.GoToAsync("//" + Routes.Tests));
        NavigateToProgressCommand = new Command(async () => await Shell.Current.GoToAsync("//" + Routes.Progress));
        NavigateToVideosCommand = new Command(async () => await Shell.Current.GoToAsync("//" + Routes.Videos));
    }

    public void Refresh()
    {
    
        UserName = string.Empty;
        ProgressValue = 0;
        UserProgress = "עוד לא התחלת – בחרו נושא ותרגלו";
    }
}