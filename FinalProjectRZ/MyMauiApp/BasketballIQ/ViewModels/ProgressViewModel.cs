using BasketballIQ.Models;
using BasketballIQ.Services;

namespace BasketballIQ.ViewModels;

public class ProgressViewModel : BaseViewModel
{
    private readonly IDatabaseService _db;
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

    public ProgressViewModel(IDatabaseService db)
    {
        _db = db;
        Title = "התקדמות אישית";
    }

    public void Refresh()
    {
        _ = LoadAsync();
    }

    private async Task LoadAsync()
    {
        int userId = AppSession.CurrentUser?.UserID ?? 0;

        var attempts = (await _db.GetTestAttemptsByUserAsync(userId))
            .Where(a => a.EndTime is not null)
            .ToList();
        var answers = await _db.GetUserAnswersAsync(userId);
        var tests = await _db.GetTestsAsync();
        var questions = await _db.GetQuestionsAsync();
        var categories = await _db.GetCategoriesAsync();

        var answeredIds = answers.Select(a => a.QuestionID).ToHashSet();
        var correctIds = answers.Where(a => a.IsCorrect).Select(a => a.QuestionID).ToHashSet();
        var categoryName = categories.ToDictionary(c => c.CategoryID, c => c.CategoryName);
        var testName = tests.ToDictionary(t => t.TestID, t => t.TestName);

        AverageScore = attempts.Count == 0 ? 0 : attempts.Average(a => a.Score);
        CompletedTests = attempts.Count;
        SuccessPercentage = questions.Count == 0
            ? 0
            : questions.Count(q => correctIds.Contains(q.QuestionID)) * 100.0 / questions.Count;

        TestHistory = attempts
            .OrderBy(a => a.StartTime)
            .Select(a => new TestHistoryModel
            {
                TestName = testName.GetValueOrDefault(a.TestID, string.Empty),
                Date = a.StartTime,
                Score = a.Score
            })
            .ToList();

        var byCategory = questions
            .GroupBy(q => q.CategoryID)
            .Where(g => g.Any(q => answeredIds.Contains(q.QuestionID)))
            .Select(g => new
            {
                Name = categoryName.GetValueOrDefault(g.Key, string.Empty),
                Percent = g.Count(q => correctIds.Contains(q.QuestionID)) * 100.0 / g.Count()
            })
            .Where(x => x.Name.Length > 0)
            .ToList();

        StrongTopics = byCategory.Where(x => x.Percent >= 70).Select(x => x.Name).ToList();
        WeakTopics = byCategory.Where(x => x.Percent < 70).Select(x => x.Name).ToList();

        _hasData = answers.Count > 0 || attempts.Count > 0;
        OnPropertyChanged(nameof(HasNoData));
    }
}