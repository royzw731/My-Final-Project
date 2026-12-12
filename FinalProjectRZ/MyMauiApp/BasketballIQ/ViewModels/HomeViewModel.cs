using System.Windows.Input;
using BasketballIQ.Helpers;
using BasketballIQ.Models;
using BasketballIQ.Services;

namespace BasketballIQ.ViewModels;

public class HomeViewModel : BaseViewModel
{
    private readonly SessionService _session;
    private readonly ProgressService _progress;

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

    public HomeViewModel(SessionService session, ProgressService progress)
    {
        _session = session;
        _progress = progress;

        Title = "ראשי";
        NavigateToRulesCommand = new Command(async () => await Shell.Current.GoToAsync("//" + Routes.Rules));
        NavigateToPracticeCommand = new Command(async () => await Shell.Current.GoToAsync("//" + Routes.PracticeTopics));
        NavigateToTestsCommand = new Command(async () => await Shell.Current.GoToAsync("//" + Routes.Tests));
        NavigateToProgressCommand = new Command(async () => await Shell.Current.GoToAsync("//" + Routes.Progress));
        NavigateToVideosCommand = new Command(async () => await Shell.Current.GoToAsync("//" + Routes.Videos));
    }

    /// <summary>נקרא בכל הצגה של המסך: שם המשתמש המחובר והתקדמות עדכנית.</summary>
    public void Refresh()
    {
        var user = _session.CurrentUser;
        UserName = user?.Username ?? string.Empty;

        var stats = user is null ? new ProgressStats() : _progress.GetStats(user.UserID);
        ProgressValue = stats.OverallProgress;
        UserProgress = stats.AnsweredQuestions == 0
            ? "עוד לא התחלת – בחרו נושא ותרגלו"
            : $"שלטת ב-{Math.Round(stats.OverallProgress * 100)}% מחומר התרגול";
    }
}