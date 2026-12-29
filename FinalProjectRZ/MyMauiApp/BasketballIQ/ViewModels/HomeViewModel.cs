using System.Windows.Input;
using BasketballIQ.Helpers;
using BasketballIQ.Models;
using BasketballIQ.Services;

namespace BasketballIQ.ViewModels;

public class HomeViewModel : BaseViewModel
{
    private readonly IDatabaseService _db;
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

    public bool CanUseLearning => AppSession.CanUseLearning;
    public bool IsGuestView => !AppSession.CanUseLearning;

    public ICommand NavigateToRulesCommand { get; }
    public ICommand NavigateToPracticeCommand { get; }
    public ICommand NavigateToTestsCommand { get; }
    public ICommand NavigateToProgressCommand { get; }
    public ICommand NavigateToVideosCommand { get; }

    public HomeViewModel(IDatabaseService db)
    {
        _db = db;
        Title = "ראשי";
        NavigateToRulesCommand = new Command(async () => await Shell.Current.GoToAsync("//" + Routes.Rules));
        NavigateToPracticeCommand = new Command(async () => await Shell.Current.GoToAsync("//" + Routes.PracticeTopics));
        NavigateToTestsCommand = new Command(async () => await Shell.Current.GoToAsync("//" + Routes.Tests));
        NavigateToProgressCommand = new Command(async () => await Shell.Current.GoToAsync("//" + Routes.Progress));
        NavigateToVideosCommand = new Command(async () => await Shell.Current.GoToAsync("//" + Routes.Videos));
    }

    public void Refresh()
    {
        UserName = AppSession.CurrentUser?.Username ?? string.Empty;
        OnPropertyChanged(nameof(CanUseLearning));
        OnPropertyChanged(nameof(IsGuestView));

        if (CanUseLearning)
            _ = LoadProgressAsync();
    }

    private async Task LoadProgressAsync()
    {
        int userId = AppSession.CurrentUser?.UserID ?? 0;

        var answers = await _db.GetUserAnswersAsync(userId);
        var questions = await _db.GetQuestionsAsync();

        var correctIds = answers.Where(a => a.IsCorrect).Select(a => a.QuestionID).ToHashSet();
        int total = questions.Count;
        int correct = questions.Count(q => correctIds.Contains(q.QuestionID));

        ProgressValue = total == 0 ? 0 : (double)correct / total;
        UserProgress = correct == 0
            ? "עוד לא ענית נכון על שאלות – בחרו נושא ותרגלו"
            : $"ענית נכון על {correct} מתוך {total} שאלות";
    }
}