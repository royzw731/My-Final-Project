using System.Text.RegularExpressions;
using System.Windows.Input;
using BasketballIQ.Helpers;
using BasketballIQ.Models;
using BasketballIQ.Services;

namespace BasketballIQ.ViewModels;

public class GuestRegisterViewModel : BaseViewModel
{
    private readonly IDatabaseService _db;
    private string _fullName = string.Empty;
    private string _username = string.Empty;
    private string _email = string.Empty;
    private string _password = string.Empty;
    private string _confirmPassword = string.Empty;

    public GuestRegisterViewModel(IDatabaseService db)
    {
        _db = db;
        Title = "הרשמה כאורח";
        SaveCommand = new Command(async () => await SaveAsync());
        CancelCommand = new Command(async () => await Shell.Current.GoToAsync(".."));
    }

    public string FullName { get => _fullName; set => SetProperty(ref _fullName, value); }
    public string Username { get => _username; set => SetProperty(ref _username, value); }
    public string Email { get => _email; set => SetProperty(ref _email, value); }
    public string Password { get => _password; set => SetProperty(ref _password, value); }
    public string ConfirmPassword { get => _confirmPassword; set => SetProperty(ref _confirmPassword, value); }

    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }

    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(FullName) || string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Email))
        {
            await ShowAsync("יש למלא שם מלא, שם משתמש ואימייל");
            return;
        }

        if (!IsValidEmail(Email.Trim()))
        {
            await ShowAsync("כתובת האימייל אינה תקינה");
            return;
        }

        if (Password != ConfirmPassword)
        {
            await ShowAsync("הסיסמאות אינן תואמות");
            return;
        }

        var user = new User
        {
            FullName = FullName,
            Username = Username,
            Email = Email
        };

        var result = await _db.RegisterGuestAsync(user, Password);
        if (!result.IsSuccess)
        {
            await ShowAsync(result.ErrorMessage);
            return;
        }

        await ShowAsync("נרשמת כאורח. אפשר להתחבר עם שם המשתמש והסיסמה");
        await Shell.Current.GoToAsync("..");
    }

    private static Task ShowAsync(string message) =>
        Shell.Current.DisplayAlertAsync("הרשמה כאורח", message, "אישור");

    private static bool IsValidEmail(string email) =>
        Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]{2,}$");
}