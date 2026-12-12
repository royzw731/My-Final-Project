using System.Windows.Input;
using BasketballIQ.Helpers;
using BasketballIQ.Models;
using BasketballIQ.Services;

namespace BasketballIQ.ViewModels;

[QueryProperty(nameof(CategoryName), "category")]
[QueryProperty(nameof(CategoryId), "categoryId")]
public class PracticeViewModel : BaseViewModel
{
    private readonly QuestionBankService _bank;
    private readonly SessionService _session;
    private readonly ProgressService _progress;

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
            LoadQuestions();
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

    public PracticeViewModel(QuestionBankService bank, SessionService session, ProgressService progress)
    {
        _bank = bank;
        _session = session;
        _progress = progress;

        Title = "תרגול שאלות";
        CheckAnswerCommand = new Command(CheckAnswer, () => SelectedAnswer is not null && !IsAnswerChecked);
        NextQuestionCommand = new Command(async () => await NextQuestionAsync());
        ShowExplanationCommand = new Command(async () => await ShowExplanationAsync());
    }

    private void LoadQuestions()
    {
        var rnd = new Random();
        _questions = _bank.GetQuestions(_categoryId).OrderBy(_ => rnd.Next()).ToList();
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

    /// <summary>בודק את התשובה, מציג משוב ושומר אותה בהיסטוריה של המשתמש המחובר.</summary>
    private void CheckAnswer()
    {
        if (SelectedAnswer is null || CurrentQuestion is null || IsAnswerChecked) return;

        var correct = SelectedAnswer.IsCorrect;
        if (correct) _correctCount++;

        _progress.RecordAnswer(new UserAnswer
        {
            UserID = _session.CurrentUser?.UserID ?? 0,
            QuestionID = CurrentQuestion.QuestionID,
            AnswerID = SelectedAnswer.AnswerID,
            AttemptID = null,   // תרגול – לא חלק ממבחן
            IsCorrect = correct
        });

        FeedbackMessage = correct ? "✔ תשובה נכונה!" : "✖ תשובה שגויה";
        FeedbackColor = correct ? Color.FromArgb("#2E9E5B") : Color.FromArgb("#D64545");
        IsAnswerChecked = true;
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