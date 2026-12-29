using System.Windows.Input;
using BasketballIQ.Helpers;
using BasketballIQ.Models;
using BasketballIQ.Services;

namespace BasketballIQ.ViewModels;

[QueryProperty(nameof(CategoryName), "category")]
[QueryProperty(nameof(CategoryId), "categoryId")]
public class PracticeViewModel : BaseViewModel
{
    private readonly IDatabaseService _db;
    private List<QuestionModel> _questions = new();
    private int _index;
    private int _correctCount;
    private int _categoryId;
    private QuestionModel? _currentQuestion;
    private AnswerModel? _selectedAnswer;
    private bool _isAnswerChecked;
    private string _feedbackMessage = string.Empty;
    private Color _feedbackColor = Colors.Transparent;
    private string _categoryName = string.Empty;

    public string CategoryName { get => _categoryName; set => SetProperty(ref _categoryName, value); }

    public int CategoryId
    {
        get => _categoryId;
        set
        {
            _categoryId = value;
            _ = LoadQuestionsAsync();
        }
    }

    public QuestionModel? CurrentQuestion { get => _currentQuestion; private set => SetProperty(ref _currentQuestion, value); }

    public string QuestionNumber => _questions.Count == 0 ? string.Empty : $"שאלה {_index + 1} מתוך {_questions.Count}";

    public AnswerModel? SelectedAnswer
    {
        get => _selectedAnswer;
        set
        {
            if (SetProperty(ref _selectedAnswer, value))
                ((Command)CheckAnswerCommand).ChangeCanExecute();
        }
    }

    public bool IsAnswerChecked
    {
        get => _isAnswerChecked;
        private set
        {
            if (SetProperty(ref _isAnswerChecked, value))
                ((Command)CheckAnswerCommand).ChangeCanExecute();
        }
    }

    public string FeedbackMessage { get => _feedbackMessage; private set => SetProperty(ref _feedbackMessage, value); }
    public Color FeedbackColor { get => _feedbackColor; private set => SetProperty(ref _feedbackColor, value); }

    public ICommand CheckAnswerCommand { get; }
    public ICommand NextQuestionCommand { get; }
    public ICommand ShowExplanationCommand { get; }

    public PracticeViewModel(IDatabaseService db)
    {
        _db = db;
        Title = "תרגול שאלות";
        CheckAnswerCommand = new Command(CheckAnswer, () => SelectedAnswer is not null && !IsAnswerChecked);
        NextQuestionCommand = new Command(async () => await NextQuestionAsync());
        ShowExplanationCommand = new Command(async () => await ShowExplanationAsync());
    }

    private async Task LoadQuestionsAsync()
    {
        _questions = await _db.GetQuestionsAsync(new QuestionFilterCriteria { SelectedCategoryID = _categoryId });
        _index = 0;
        _correctCount = 0;
        ShowCurrent();
    }

    private void ShowCurrent()
    {
        CurrentQuestion = _questions.ElementAtOrDefault(_index);
        SelectedAnswer = null;
        IsAnswerChecked = false;
        FeedbackMessage = string.Empty;
        OnPropertyChanged(nameof(QuestionNumber));
    }

    private void CheckAnswer()
    {
        if (SelectedAnswer is null || CurrentQuestion is null || IsAnswerChecked) return;

        var answer = SelectedAnswer;
        var question = CurrentQuestion;
        var correct = answer.IsCorrect;
        if (correct) _correctCount++;

        _ = SaveAnswerAsync(question, answer);

        FeedbackMessage = correct ? "✔ תשובה נכונה!" : "✖ תשובה שגויה";
        FeedbackColor = correct ? Color.FromArgb("#2E9E5B") : Color.FromArgb("#D64545");
        IsAnswerChecked = true;
    }

    private async Task SaveAnswerAsync(QuestionModel question, AnswerModel answer)
    {
        await _db.SaveUserAnswerAsync(new UserAnswer
        {
            UserID = AppSession.CurrentUser?.UserID ?? 0,
            QuestionID = question.QuestionID,
            AnswerID = answer.AnswerID,
            IsCorrect = answer.IsCorrect
        });
    }

    private async Task NextQuestionAsync()
    {
        if (_index + 1 >= _questions.Count)
        {
            await Shell.Current.DisplayAlertAsync("סיימת!",
                $"ענית על {_questions.Count} שאלות. תשובות נכונות: {_correctCount}.", "אישור");
            await Shell.Current.GoToAsync("..");
            return;
        }

        _index++;
        ShowCurrent();
    }

    private async Task ShowExplanationAsync()
    {
        if (CurrentQuestion is null) return;

        var correct = SelectedAnswer?.IsCorrect == true;
        var correctText = CurrentQuestion.Answers.First(a => a.IsCorrect).AnswerText;
        await Shell.Current.GoToAsync(
            $"{Routes.Explanation}?correct={correct}" +
            $"&answer={Uri.EscapeDataString(correctText)}" +
            $"&explanation={Uri.EscapeDataString(CurrentQuestion.Explanation)}" +
            $"&rule={Uri.EscapeDataString(CurrentQuestion.RuleReference)}");
    }
}