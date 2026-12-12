using BasketballIQ.Models;
using BasketballIQ.Services;

namespace BasketballIQ.ViewModels;

public class ProgressViewModel : BaseViewModel
{
    private readonly SessionService _session;
    private readonly ProgressService _progress;

    private double _averageScore;
    private int _completedTests;
    private double _successPercentage;
    private bool _hasData;
    private List<TestHistoryModel> _testHistory = new();
    private List<string> _strongTopics = new();
    private List<string> _weakTopics = new();

    public double AverageScore { get => _averageScore; private set => SetProperty(ref _averageScore, value); }
    public int CompletedTests { get => _completedTests; private set => SetProperty(ref _completedTests, value); }

    public double SuccessPercentage
    {
        get => _successPercentage;
        private set
        {
            if (SetProperty(ref _successPercentage, value))
                OnPropertyChanged(nameof(SuccessValue));
        }
    }

    public double SuccessValue => SuccessPercentage / 100;
    public bool HasNoData => !_hasData;

    public List<TestHistoryModel> TestHistory { get => _testHistory; private set => SetProperty(ref _testHistory, value); }
    public List<string> StrongTopics { get => _strongTopics; private set => SetProperty(ref _strongTopics, value); }
    public List<string> WeakTopics { get => _weakTopics; private set => SetProperty(ref _weakTopics, value); }

    public ProgressViewModel(SessionService session, ProgressService progress)
    {
        _session = session;
        _progress = progress;
        Title = "התקדמות אישית";
    }

    /// <summary>טוען את נתוני ההתקדמות של המשתמש המחובר. משתמש חדש מתחיל מאפס.</summary>
    public void Refresh()
    {
        var user = _session.CurrentUser;
        var stats = user is null ? new ProgressStats() : _progress.GetStats(user.UserID);

        AverageScore = stats.AverageScore;
        CompletedTests = stats.CompletedTests;
        SuccessPercentage = stats.SuccessPercentage;
        TestHistory = stats.History;
        StrongTopics = stats.StrongTopics;
        WeakTopics = stats.WeakTopics;

        _hasData = stats.AnsweredQuestions > 0;
        OnPropertyChanged(nameof(HasNoData));
    }
}