using System.Windows.Input;
using BasketballIQ.Helpers;
using BasketballIQ.Models;
using BasketballIQ.Services;

namespace BasketballIQ.ViewModels;

public class LoginViewModel : BaseViewModel
{
    private readonly IDatabaseService _dbService;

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
    public ICommand GoToGuestRegisterCommand { get; }

    public LoginViewModel(IDatabaseService dbService)
    {
        _dbService = dbService;

        Title = "התחברות";
        LoginCommand = new Command(async () => await LoginAsync());
        GoToRegisterCommand = new Command(async () => await Shell.Current.GoToAsync("//" + Routes.Register));
        GoToGuestRegisterCommand = new Command(async () => await Shell.Current.GoToAsync(Routes.GuestRegister));
    }

    public void Reset()
    {
        Username = string.Empty;
        Password = string.Empty;
        ErrorMessage = string.Empty;
    }

    private async Task LoginAsync()
    {
        if (IsLoading)
            return;

        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "יש להזין שם משתמש וסיסמה";
            return;
        }

        IsLoading = true;
        ErrorMessage = string.Empty;

        try
        {
            var result = await _dbService.ValidateUserAsync(Username.Trim(), Password);

            if (!result.IsSuccess || result.AuthenticatedUser is null)
            {
                ErrorMessage = result.ErrorMessage;
                return;
            }

            AppSession.SignIn(result.AuthenticatedUser);

            string target = AppSession.IsVisitor ? Routes.GuestHome : Routes.Home;
            await Shell.Current.GoToAsync("//" + target);
        }
        catch (Exception ex)
        {
            ErrorMessage = "אירעה שגיאה בהתחברות, נסו שוב: " + ex.Message;
        }
        finally
        {
            IsLoading = false;
        }
    }
}