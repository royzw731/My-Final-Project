using System.Windows.Input;
using BasketballIQ.Helpers;
using BasketballIQ.Services;

namespace BasketballIQ.ViewModels;

public class RegisterViewModel : BaseViewModel
{
    private readonly UserService _users;
    private readonly SessionService _session;

    private string _fullName = string.Empty;
    private string _username = string.Empty;
    private string _email = string.Empty;
    private string _password = string.Empty;
    private string _selectedUserType = "שופט";
    private string _errorMessage = string.Empty;

    public string FullName { get => _fullName; set => SetProperty(ref _fullName, value); }
    public string Username { get => _username; set => SetProperty(ref _username, value); }
    public string Email { get => _email; set => SetProperty(ref _email, value); }
    public string Password { get => _password; set => SetProperty(ref _password, value); }

    public List<string> UserTypes { get; } = new() { "שופט", "מאמן", "שחקן", "חובב כדורסל" };

    public string SelectedUserType { get => _selectedUserType; set => SetProperty(ref _selectedUserType, value); }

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

    public ICommand RegisterCommand { get; }
    public ICommand BackToLoginCommand { get; }

    public RegisterViewModel(UserService users, SessionService session)
    {
        _users = users;
        _session = session;
        Title = "הרשמה";
        RegisterCommand = new Command(async () => await RegisterAsync());
        BackToLoginCommand = new Command(async () => await Shell.Current.GoToAsync("//" + Routes.Login));
    }

    private async Task RegisterAsync()
    {
        // בדיקת תקינות, ייחודיות שם המשתמש והדוא"ל, והצפנת הסיסמה – בתוך UserService
        var result = _users.Register(FullName, Username, Email, Password, SelectedUserType);
        if (!result.IsSuccess)
        {
            ErrorMessage = result.ErrorMessage;
            return;
        }

        ErrorMessage = string.Empty;
        _session.SignIn(result.AuthenticatedUser!);

        FullName = Username = Email = Password = string.Empty;
        await Shell.Current.GoToAsync("//" + Routes.Home);
    }
}