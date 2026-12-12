using System.Windows.Input;
using BasketballIQ.Helpers;
using BasketballIQ.Services;

namespace BasketballIQ.ViewModels;

public class SettingsViewModel : BaseViewModel
{
    private readonly UserService _users;
    private readonly SessionService _session;

    private string _fullName = string.Empty;
    private string _email = string.Empty;
    private string _userType = string.Empty;
    private string _currentPassword = string.Empty;
    private string _newPassword = string.Empty;
    private bool _practiceReminders = true;

    public string FullName { get => _fullName; set => SetProperty(ref _fullName, value); }
    public string Email { get => _email; set => SetProperty(ref _email, value); }
    public string UserType { get => _userType; private set => SetProperty(ref _userType, value); }
    public string CurrentPassword { get => _currentPassword; set => SetProperty(ref _currentPassword, value); }
    public string NewPassword { get => _newPassword; set => SetProperty(ref _newPassword, value); }
    public bool PracticeReminders { get => _practiceReminders; set => SetProperty(ref _practiceReminders, value); }

    public ICommand SaveDetailsCommand { get; }
    public ICommand ChangePasswordCommand { get; }
    public ICommand LogoutCommand { get; }

    public SettingsViewModel(UserService users, SessionService session)
    {
        _users = users;
        _session = session;
        Title = "הגדרות";

        SaveDetailsCommand = new Command(async () => await SaveDetailsAsync());
        ChangePasswordCommand = new Command(async () => await ChangePasswordAsync());
        LogoutCommand = new Command(async () =>
        {
            _session.SignOut();
            await Shell.Current.GoToAsync("//" + Routes.Login);
        });
    }

    /// <summary>טוען את פרטי המשתמש המחובר.</summary>
    public void Refresh()
    {
        var user = _session.CurrentUser;
        if (user is null) return;

        FullName = user.FullName;
        Email = user.Email;
        UserType = user.UserType;
        CurrentPassword = string.Empty;
        NewPassword = string.Empty;
    }

    private async Task SaveDetailsAsync()
    {
        if (_session.CurrentUser is null) return;
        var result = _users.UpdateDetails(_session.CurrentUser, FullName, Email);
        await Shell.Current.DisplayAlertAsync("הגדרות", result.IsSuccess ? result.Message : result.ErrorMessage, "אישור");
    }

    private async Task ChangePasswordAsync()
    {
        if (_session.CurrentUser is null) return;
        var result = _users.ChangePassword(_session.CurrentUser, CurrentPassword, NewPassword);
        if (result.IsSuccess)
        {
            CurrentPassword = string.Empty;
            NewPassword = string.Empty;
        }
        await Shell.Current.DisplayAlertAsync("הגדרות", result.IsSuccess ? result.Message : result.ErrorMessage, "אישור");
    }
}