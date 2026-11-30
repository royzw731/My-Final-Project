using System.Windows.Input;
using BasketballIQ.Helpers;
using BasketballIQ.Models;

namespace BasketballIQ.ViewModels;

public class ResultsViewModel : BaseViewModel
{
    public ResultModel Result { get; } = new()
    {
        Score = 80,
        CorrectAnswers = 16,
        IncorrectAnswers = 4,
        Percentage = 80
    };

    public string ScoreText => Result.Score.ToString();
    public string PercentageText => $"{Result.Percentage:0}%";
    public string Summary => "כל הכבוד! יש לך הבנה טובה של החוקה. כדאי לחזק את נושא העבירות הטכניות.";

    public ICommand ReviewAnswersCommand { get; }
    public ICommand AnotherTestCommand { get; }
    public ICommand GoHomeCommand { get; }

    public ResultsViewModel()
    {
        Title = "תוצאות המבחן";
        ReviewAnswersCommand = new Command(async () =>
            await Shell.Current.DisplayAlert("צפייה בתשובות", "מסך סקירת התשובות יתווסף בשלב הבא של הפרויקט.", "אישור"));
        AnotherTestCommand = new Command(async () => await Shell.Current.GoToAsync("//" + Routes.Tests));
        GoHomeCommand = new Command(async () => await Shell.Current.GoToAsync("//" + Routes.Home));
    }
}