using BasketballIQ.Models;

namespace BasketballIQ.ViewModels;

public class ProgressViewModel : BaseViewModel
{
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

    public ProgressViewModel()
    {
        Title = "התקדמות אישית";
    }

    public void Refresh()
    {
        AverageScore = 0;
        CompletedTests = 0;
        SuccessPercentage = 0;
        TestHistory = new();
        StrongTopics = new();
        WeakTopics = new();

        _hasData = false;
        OnPropertyChanged(nameof(HasNoData));
    }
}