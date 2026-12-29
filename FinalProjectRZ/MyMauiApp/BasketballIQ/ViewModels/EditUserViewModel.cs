using System.Text.RegularExpressions;
using System.Windows.Input;
using BasketballIQ.Helpers;
using BasketballIQ.Models;
using BasketballIQ.Services;

namespace BasketballIQ.ViewModels;

public class EditUserViewModel : BaseViewModel
{
    private readonly IDatabaseService _db;
    private int _userId;
    private string _username = string.Empty;
    private string _fullName = string.Empty;
    private string _email = string.Empty;
    private bool _isAdmin;
    private bool _isBlocked;
    private bool _isSelf;
    private string _originalRole = UserRoles.Registered;

    public string Username { get => _username; private set => SetProperty(ref _username, value); }
    public string FullName { get => _fullName; set => SetProperty(ref _fullName, value); }
    public string Email { get => _email; set => SetProperty(ref _email, value); }
    public bool IsAdmin { get => _isAdmin; set => SetProperty(ref _isAdmin, value); }
    public bool IsBlocked { get => _isBlocked; set => SetProperty(ref _isBlocked, value); }

    public bool IsSelf
    {
        get => _isSelf;
        private set
        {
            if (SetProperty(ref _isSelf, value))
                OnPropertyChanged(nameof(CanChangeRights));
        }
    }

    public bool CanChangeRights => !IsSelf;

    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }

    public EditUserViewModel(IDatabaseService db)
    {
        _db = db;
        Title = "עריכת משתמש";
        SaveCommand = new Command(async () => await SaveAsync());
        CancelCommand = new Command(async () =>
        {
            AppSession.ClearSelectedUser();
            await Shell.Current.GoToAsync("..");
        });
    }

    public void Load()
    {
        var user = AppSession.SelectedUser;
        if (user is null)
            return;

        _userId = user.UserID;
        Username = user.Username;
        FullName = user.FullName;
        Email = user.Email;
        _originalRole = user.Role;
        IsAdmin = user.Role == UserRoles.Admin;
        IsBlocked = user.IsBlocked;
        IsSelf = AppSession.CurrentUser?.UserID == user.UserID;
    }

    private async Task SaveAsync()
    {
        if (AppSession.SelectedUser is null)
        {
            await ShowAsync("לא נבחר משתמש לעריכה");
            await Shell.Current.GoToAsync("..");
            return;
        }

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
            var role = IsAdmin ? UserRoles.Admin
                : _originalRole == UserRoles.Guest ? UserRoles.Guest
                : UserRoles.Registered;
            var result = await _db.AdminUpdateUserAsync(_userId, FullName, Email, role, IsBlocked);

            if (!result.IsSuccess)
            {
                await ShowAsync(result.ErrorMessage);
                return;
            }

            AppSession.ClearSelectedUser();
            await Shell.Current.GoToAsync("..");
        }
        catch (UnauthorizedAccessException ex)
        {
            await ShowAsync(ex.Message);
        }
    }

    private static Task ShowAsync(string message) =>
        Shell.Current.DisplayAlertAsync("עריכת משתמש", message, "אישור");

    private static bool IsValidEmail(string email) =>
        Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]{2,}$");
}