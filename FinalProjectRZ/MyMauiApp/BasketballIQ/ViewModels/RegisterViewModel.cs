using System.Windows.Input;
using BasketballIQ.Helpers;
using BasketballIQ.Models;
using BasketballIQ.Services;
using System.Text.RegularExpressions;

namespace BasketballIQ.ViewModels;

public class RegisterViewModel : BaseViewModel
{
    private readonly IDatabaseService _dbService;
    private bool _isRegistering;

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

    public RegisterViewModel(IDatabaseService dbService)
    {
        _dbService = dbService;

        Title = "הרשמה";
        RegisterCommand = new Command(async () => await RegisterAsync());
        BackToLoginCommand = new Command(async () => await Shell.Current.GoToAsync("//" + Routes.Login));
    }

    private async Task RegisterAsync()
    {
        if (_isRegistering)
            return;

        if (string.IsNullOrWhiteSpace(FullName) || string.IsNullOrWhiteSpace(Username) ||
            string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "יש למלא את כל השדות";
            return;
        }

        if (Username.Trim().Length < 3)
        {
            ErrorMessage = "שם המשתמש חייב להכיל לפחות 3 תווים";
            return;
        }

        if (!IsValidEmail(Email.Trim()))
        {
            ErrorMessage = "כתובת האימייל אינה תקינה";
            return;
        }

        if (Password.Length < 6 || !Password.Any(char.IsLetter) || !Password.Any(char.IsDigit))
        {
            ErrorMessage = "הסיסמה חייבת להכיל לפחות 6 תווים, כולל אות וספרה";
            return;
        }

        _isRegistering = true;
        ErrorMessage = string.Empty;

        try
        {
            var user = new User
            {
                FullName = FullName.Trim(),
                Username = Username.Trim(),
                Email = Email.Trim(),
                UserType = SelectedUserType
            };

            if (await _dbService.DoesUserExistAsync(user.Username))
            {
                ErrorMessage = "שם המשתמש כבר קיים במערכת";
                return;
            }


            var result = await _dbService.RegisterUserAsync(user, Password);

            if (!result.IsSuccess)
            {
                ErrorMessage = result.ErrorMessage;
                return;
            }

            FullName = Username = Email = Password = string.Empty;

            await Shell.Current.DisplayAlertAsync("הרשמה", "החשבון נוצר בהצלחה! כעת אפשר להתחבר.", "אישור");
            await Shell.Current.GoToAsync("//" + Routes.Login);
        }
        catch (Exception)
        {
            ErrorMessage = "אירעה שגיאה בהרשמה, נסו שוב";
        }
        finally
        {
            _isRegistering = false;
        }
    }

    private static bool IsValidEmail(string email) =>
        Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]{2,}$");
}