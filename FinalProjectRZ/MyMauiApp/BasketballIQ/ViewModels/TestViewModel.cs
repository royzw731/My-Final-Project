using System.Windows.Input;
using BasketballIQ.Helpers;
using BasketballIQ.Models;
using BasketballIQ.Services;
using Microsoft.Maui.Dispatching;

namespace BasketballIQ.ViewModels;

[QueryProperty(nameof(TestName), "name")]
[QueryProperty(nameof(TestId), "testId")]
public class TestViewModel : BaseViewModel
{
    private readonly IDatabaseService _db;
    private List<QuestionModel> _questions = new();
    private List<AnswerModel?> _chosenAnswers = new();
    private DateTime _startTime = DateTime.Now;
    private bool _isFinished;
    private int _currentQuestionIndex;
    private QuestionModel? _currentQuestion;
    private AnswerModel? _selectedAnswer;
    private string _testName = string.Empty;
    private int _testId;
    private TimeSpan _remaining;
    private IDispatcherTimer? _timer;

    public string TestName { get => _testName; set => SetProperty(ref _testName, value); }

    public int TestId
    {
        get => _testId;
        set
        {
            _testId = value;
            _ = LoadTestAsync();
        }
    }

    public int CurrentQuestionIndex
    {
        get => _currentQuestionIndex;
        private set
        {
            if (SetProperty(ref _currentQuestionIndex, value))
            {
                OnPropertyChanged(nameof(QuestionNumber));
                OnPropertyChanged(nameof(Progress));
                OnPropertyChanged(nameof(IsLastQuestion));
            }
        }
    }

    public QuestionModel? CurrentQuestion
    {
        get => _currentQuestion;
        private set => SetProperty(ref _currentQuestion, value);
    }

    public AnswerModel? SelectedAnswer
    {
        get => _selectedAnswer;
        set => SetProperty(ref _selectedAnswer, value);
    }

    public string QuestionNumber => _questions.Count == 0
        ? string.Empty
        : $"שאלה {CurrentQuestionIndex + 1} מתוך {_questions.Count}";

    public double Progress => _questions.Count == 0
        ? 0
        : (CurrentQuestionIndex + 1) / (double)_questions.Count;

    public bool IsLastQuestion => _questions.Count == 0 || CurrentQuestionIndex >= _questions.Count - 1;

    public string RemainingTime => $"⏱ {(int)_remaining.TotalMinutes:00}:{_remaining.Seconds:00}";

    public ICommand NextQuestionCommand { get; }
    public ICommand FinishTestCommand { get; }

    public TestViewModel(IDatabaseService db)
    {
        _db = db;
        Title = "מבחן";

        NextQuestionCommand = new Command(() =>
        {
            if (IsLastQuestion) return;
            _chosenAnswers[CurrentQuestionIndex] = SelectedAnswer;
            CurrentQuestionIndex++;
            CurrentQuestion = _questions[CurrentQuestionIndex];
            SelectedAnswer = null;
        });

        FinishTestCommand = new Command(async () => await FinishTestAsync());
    }

    private async Task LoadTestAsync()
    {
        var test = (await _db.GetTestsAsync()).FirstOrDefault(t => t.TestID == _testId);
        int count = test?.NumberOfQuestions ?? 10;
        int minutes = test?.TimeLimit ?? 10;

        _questions = await _db.GetRandomQuestionsAsync(count);
        _chosenAnswers = new List<AnswerModel?>(new AnswerModel?[_questions.Count]);
        _startTime = DateTime.Now;
        _isFinished = false;

        CurrentQuestionIndex = 0;
        CurrentQuestion = _questions.FirstOrDefault();
        SelectedAnswer = null;

        OnPropertyChanged(nameof(QuestionNumber));
        OnPropertyChanged(nameof(Progress));
        OnPropertyChanged(nameof(IsLastQuestion));

        StartTimer(minutes);
    }

    private void StartTimer(int minutes)
    {
        StopTimer();

        _remaining = TimeSpan.FromMinutes(minutes);
        OnPropertyChanged(nameof(RemainingTime));

        _timer = Application.Current!.Dispatcher.CreateTimer();
        _timer.Interval = TimeSpan.FromSeconds(1);
        _timer.Tick += OnTimerTick;
        _timer.Start();
    }

    public void StopTimer()
    {
        if (_timer is null) return;

        _timer.Stop();
        _timer.Tick -= OnTimerTick;
        _timer = null;
    }

    private async void OnTimerTick(object? sender, EventArgs e)
    {
        if (_isFinished) return;

        _remaining -= TimeSpan.FromSeconds(1);
        OnPropertyChanged(nameof(RemainingTime));

        if (_remaining > TimeSpan.Zero) return;

        _remaining = TimeSpan.Zero;
        OnPropertyChanged(nameof(RemainingTime));
        StopTimer();

        await Shell.Current.DisplayAlertAsync("הזמן נגמר", "המבחן הסתיים אוטומטית.", "אישור");
        await FinishTestAsync();
    }

    private async Task FinishTestAsync()
    {
        if (_isFinished) return;
        _isFinished = true;
        StopTimer();

        if (_questions.Count > 0)
            _chosenAnswers[CurrentQuestionIndex] = SelectedAnswer;

        int userId = AppSession.CurrentUser?.UserID ?? 0;
        int total = _questions.Count;
        int correct = _chosenAnswers.Count(a => a?.IsCorrect == true);
        int incorrect = total - correct;
        int score = total == 0 ? 0 : (int)Math.Round(correct * 100.0 / total);

        var attempt = new TestAttempt
        {
            UserID = userId,
            TestID = _testId,
            Score = score,
            StartTime = _startTime,
            EndTime = DateTime.Now
        };
        await _db.SaveTestAttemptAsync(attempt);

        for (int i = 0; i < total; i++)
        {
            var answer = _chosenAnswers[i];
            if (answer is null) continue;

            await _db.SaveUserAnswerAsync(new UserAnswer
            {
                UserID = userId,
                QuestionID = _questions[i].QuestionID,
                AnswerID = answer.AnswerID,
                AttemptID = attempt.AttemptID,
                IsCorrect = answer.IsCorrect
            });
        }

        await Shell.Current.GoToAsync(
            $"{Routes.Results}?correct={correct}&incorrect={incorrect}&testName={Uri.EscapeDataString(TestName)}");
    }
}