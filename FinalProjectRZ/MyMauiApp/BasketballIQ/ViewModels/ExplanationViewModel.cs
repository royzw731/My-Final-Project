using System.Windows.Input;

namespace BasketballIQ.ViewModels;

[QueryProperty(nameof(IsCorrect), "correct")]
[QueryProperty(nameof(CorrectAnswer), "answer")]
[QueryProperty(nameof(Explanation), "explanation")]
[QueryProperty(nameof(RuleReference), "rule")]
public class ExplanationViewModel : BaseViewModel
{
    private bool _isCorrect;
    private string _correctAnswer = string.Empty;
    private string _explanation = string.Empty;
    private string _ruleReference = string.Empty;

    public bool IsCorrect
    {
        get => _isCorrect;
        set
        {
            if (SetProperty(ref _isCorrect, value))
            {
                OnPropertyChanged(nameof(ResultText));
                OnPropertyChanged(nameof(ResultColor));
            }
        }
    }

    public string ResultText => IsCorrect ? "✔ ענית נכון!" : "✖ התשובה שגויה";
    public Color ResultColor => IsCorrect ? Color.FromArgb("#2E9E5B") : Color.FromArgb("#D64545");

    public string CorrectAnswer { get => _correctAnswer; set => SetProperty(ref _correctAnswer, value); }
    public string Explanation { get => _explanation; set => SetProperty(ref _explanation, value); }
    public string RuleReference { get => _ruleReference; set => SetProperty(ref _ruleReference, value); }

    public ICommand BackCommand { get; }

    public ExplanationViewModel()
    {
        Title = "הסבר לתשובה";
        BackCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
    }
}