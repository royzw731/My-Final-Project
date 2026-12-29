using System.Windows.Input;
using BasketballIQ.Helpers;
using BasketballIQ.Models;

namespace BasketballIQ.ViewModels;

[QueryProperty(nameof(CorrectCount), "correct")]
[QueryProperty(nameof(IncorrectCount), "incorrect")]
[QueryProperty(nameof(TestName), "testName")]
public class ResultsViewModel : BaseViewModel
{
    private int _correctCount;
    private int _incorrectCount;
    private string _testName = string.Empty;

    public int CorrectCount
    {
        get => _correctCount;
        set
        {
            _correctCount = value;
            Recalculate();
        }
    }

    public int IncorrectCount
    {
        get => _incorrectCount;
        set
        {
            _incorrectCount = value;
            Recalculate();
        }
    }

    public string TestName { get => _testName; set => SetProperty(ref _testName, value); }

    public ResultModel Result { get; private set; } = new();

    public string ScoreText => Result.Score.ToString();
    public string PercentageText => $"{Result.Percentage:0}%";
    public string Summary { get; private set; } = string.Empty;

    public ICommand ReviewAnswersCommand { get; }
    public ICommand AnotherTestCommand { get; }
    public ICommand GoHomeCommand { get; }

    public ResultsViewModel()
    {
        Title = "תוצאות המבחן";
        ReviewAnswersCommand = new Command(async () =>
            await Shell.Current.DisplayAlertAsync("צפייה בתשובות", "מסך סקירת התשובות יתווסף בשלב הבא של הפרויקט.", "אישור"));
        AnotherTestCommand = new Command(async () => await Shell.Current.GoToAsync("//" + Routes.Tests));
        GoHomeCommand = new Command(async () => await Shell.Current.GoToAsync("//" + Routes.Home));
    }

    private void Recalculate()
    {
        int total = _correctCount + _incorrectCount;
        double percentage = total == 0 ? 0 : _correctCount * 100.0 / total;

        Result = new ResultModel
        {
            Score = (int)Math.Round(percentage),
            CorrectAnswers = _correctCount,
            IncorrectAnswers = _incorrectCount,
            Percentage = percentage
        };

        Summary = percentage >= 80
            ? "כל הכבוד! יש לך הבנה טובה של החוקה."
            : percentage >= 60
                ? "יפה! עוד קצת תרגול ותשפרו את התוצאה."
                : "כדאי לחזור על החוקה ולתרגל את הנושאים שטעיתם בהם.";

        OnPropertyChanged(nameof(Result));
        OnPropertyChanged(nameof(ScoreText));
        OnPropertyChanged(nameof(PercentageText));
        OnPropertyChanged(nameof(Summary));
    }
}