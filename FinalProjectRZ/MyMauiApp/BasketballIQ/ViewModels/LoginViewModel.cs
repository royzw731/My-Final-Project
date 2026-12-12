using System.Windows.Input;
using BasketballIQ.Helpers;
using BasketballIQ.Services;

namespace BasketballIQ.ViewModels;

public class LoginViewModel : BaseViewModel
{
    private readonly UserService _users;
    private readonly SessionService _session;

    private string _username = string.Empty;
    private string _password = string.Empty;
    private string _errorMessage = string.Empty;
    private bool _isLoading;

    public string Username { get => _username; set => SetProperty(ref _username, value); }
    public string Password { get => _password; set => SetProperty(ref _password, value); }

    public string ErrorMessage
    {
        get => _errorMessage;
        set
        {
            if (SetProperty(ref _errorMessage, value))
                OnPropertyChanged(nameof(HasError));
        }
    }

    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);
    public bool IsLoading { get => _isLoading; set => SetProperty(ref _isLoading, value); }

    public ICommand LoginCommand { get; }
    public ICommand GoToRegisterCommand { get; }

    public LoginViewModel(UserService users, SessionService session)
    {
        _users = users;
        _session = session;
        Title = "התחברות";
        LoginCommand = new Command(async () => await LoginAsync());
        GoToRegisterCommand = new Command(async () => await Shell.Current.GoToAsync("//" + Routes.Register));
    }

    /// <summary>מנקה את השדות כשהמסך מוצג (למשל אחרי התנתקות).</summary>
    public void Reset()
    {
        Username = string.Empty;
        Password = string.Empty;
        ErrorMessage = string.Empty;
    }

    private async Task LoginAsync()
    {
        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "יש להזין שם משתמש וסיסמה";
            return;
        }

        IsLoading = true;
        ErrorMessage = string.Empty;
        await Task.Delay(300);

        // בדיקה מול המשתמשים הרשומים: קיים משתמש, והסיסמה תואמת ל-Hash השמור
        var result = _users.Login(Username, Password);
        IsLoading = false;

        if (!result.IsSuccess)
        {
            Password = string.Empty;
            ErrorMessage = result.ErrorMessage;
            return;
        }

        _session.SignIn(result.AuthenticatedUser!);
        await Shell.Current.GoToAsync("//" + Routes.Home);
    }
}