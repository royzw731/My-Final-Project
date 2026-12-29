using System.Text.RegularExpressions;
using System.Windows.Input;
using BasketballIQ.Models;
using BasketballIQ.Services;

namespace BasketballIQ.ViewModels;

public class ProfileViewModel : BaseViewModel
{
    private readonly IDatabaseService _db;
    private string _fullName = string.Empty;
    private string _email = string.Empty;
    private string _userType = string.Empty;
    private string _roleText = string.Empty;
    private string _currentPassword = string.Empty;
    private string _newPassword = string.Empty;

    public string FullName { get => _fullName; set => SetProperty(ref _fullName, value); }
    public string Email { get => _email; set => SetProperty(ref _email, value); }
    public string UserType { get => _userType; private set => SetProperty(ref _userType, value); }
    public string RoleText { get => _roleText; private set => SetProperty(ref _roleText, value); }
    public string CurrentPassword { get => _currentPassword; set => SetProperty(ref _currentPassword, value); }
    public string NewPassword { get => _newPassword; set => SetProperty(ref _newPassword, value); }

    public ICommand SaveDetailsCommand { get; }
    public ICommand ChangePasswordCommand { get; }

    public ProfileViewModel(IDatabaseService db)
    {
        _db = db;
        Title = "הפרופיל שלי";
        SaveDetailsCommand = new Command(async () => await SaveDetailsAsync());
        ChangePasswordCommand = new Command(async () => await ChangePasswordAsync());
    }

    public void Refresh()
    {
        var user = AppSession.CurrentUser;
        if (user is null)
            return;

        FullName = user.FullName;
        Email = user.Email;
        UserType = user.UserType;
        RoleText = user.RoleDisplayName;
        CurrentPassword = string.Empty;
        NewPassword = string.Empty;
    }

    private async Task SaveDetailsAsync()
    {
        if (string.IsNullOrWhiteSpace(FullName) || string.IsNullOrWhiteSpace(Email))
        {
            await ShowAsync("יש למלא שם מלא ואימייל");
            return;
        }

        if (!IsValidEmail(Email.Trim()))
        {
            await ShowAsync("כתובת האימייל אינה תקינה");
            return;
        }

        try
        {
            var result = await _db.UpdateOwnProfileAsync(FullName, Email);
            await ShowAsync(result.IsSuccess ? result.Message : result.ErrorMessage);
            if (result.IsSuccess)
                Refresh();
        }
        catch (UnauthorizedAccessException ex)
        {
            await ShowAsync(ex.Message);
        }
    }

    private async Task ChangePasswordAsync()
    {
        if (string.IsNullOrWhiteSpace(CurrentPassword))
        {
            await ShowAsync("יש להזין את הסיסמה הנוכחית");
            return;
        }

        try
        {
            var result = await _db.ChangeOwnPasswordAsync(CurrentPassword, NewPassword);
            await ShowAsync(result.IsSuccess ? result.Message : result.ErrorMessage);
            if (result.IsSuccess)
            {
                CurrentPassword = string.Empty;
                NewPassword = string.Empty;
            }
        }
        catch (UnauthorizedAccessException ex)
        {
            await ShowAsync(ex.Message);
        }
    }

    private static Task ShowAsync(string message) =>
        Shell.Current.DisplayAlertAsync("הפרופיל שלי", message, "אישור");

    private static bool IsValidEmail(string email) =>
        Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]{2,}$");
}