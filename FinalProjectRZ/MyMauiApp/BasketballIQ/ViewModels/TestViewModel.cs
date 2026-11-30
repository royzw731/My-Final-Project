using System.Windows.Input;
using BasketballIQ.Helpers;
using BasketballIQ.Models;

namespace BasketballIQ.ViewModels;

[QueryProperty(nameof(TestName), "name")]
public class TestViewModel : BaseViewModel
{
    private readonly List<QuestionModel> _questions = SampleData.GetQuestions();
    private int _currentQuestionIndex;
    private QuestionModel _currentQuestion;
    private AnswerModel? _selectedAnswer;
    private string _testName = string.Empty;

    public string TestName { get => _testName; set => SetProperty(ref _testName, value); }

    public List<QuestionModel> Questions => _questions;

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

    public QuestionModel CurrentQuestion
    {
        get => _currentQuestion;
        private set => SetProperty(ref _currentQuestion, value);
    }

    public AnswerModel? SelectedAnswer
    {
        get => _selectedAnswer;
        set => SetProperty(ref _selectedAnswer, value);
    }

    public string QuestionNumber => $"שאלה {CurrentQuestionIndex + 1} מתוך {_questions.Count}";
    public double Progress => (CurrentQuestionIndex + 1) / (double)_questions.Count;
    public bool IsLastQuestion => CurrentQuestionIndex == _questions.Count - 1;

  
    public string RemainingTime => "⏱ 14:32";

    public ICommand NextQuestionCommand { get; }
    public ICommand FinishTestCommand { get; }

    public TestViewModel()
    {
        Title = "מבחן";
        _currentQuestion = _questions[0];

        NextQuestionCommand = new Command(() =>
        {
            if (IsLastQuestion) return;
            CurrentQuestionIndex++;
            CurrentQuestion = _questions[CurrentQuestionIndex];
            SelectedAnswer = null;
        });

        FinishTestCommand = new Command(async () => await Shell.Current.GoToAsync(Routes.Results));
    }
}