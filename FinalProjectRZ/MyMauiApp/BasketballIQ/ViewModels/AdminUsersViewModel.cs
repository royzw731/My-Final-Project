using System.Collections.ObjectModel;
using System.Windows.Input;
using BasketballIQ.Helpers;
using BasketballIQ.Models;
using BasketballIQ.Services;

namespace BasketballIQ.ViewModels;

public class AdminUsersViewModel : BaseViewModel
{
    private readonly IDatabaseService _db;

    public ObservableCollection<UserItemViewModel> Users { get; } = new();

    public AdminUsersViewModel(IDatabaseService db)
    {
        _db = db;
        Title = "ניהול משתמשים";
    }

    public async Task LoadAsync()
    {
        try
        {
            var users = await _db.GetAllUsersAsync();
            Users.Clear();
            foreach (var user in users)
                Users.Add(new UserItemViewModel(user, this));
        }
        catch (UnauthorizedAccessException ex)
        {
            await Shell.Current.DisplayAlertAsync("גישה נדחתה", ex.Message, "אישור");
            await Shell.Current.GoToAsync("//" + Routes.Home);
        }
    }

    internal Task ToggleBlockAsync(UserItemViewModel item) =>
        RunAsync(() => _db.AdminUpdateUserAsync(item.UserId, item.FullName, item.Email, item.Role, !item.IsBlocked));

    internal Task ToggleAdminAsync(UserItemViewModel item)
    {
        var newRole = item.IsAdmin ? UserRoles.Registered : UserRoles.Admin;
        return RunAsync(() => _db.AdminUpdateUserAsync(item.UserId, item.FullName, item.Email, newRole, item.IsBlocked));
    }

    internal async Task DeleteAsync(UserItemViewModel item)
    {
        bool confirm = await Shell.Current.DisplayAlertAsync(
            "מחיקת משתמש", $"למחוק את {item.Username}? הפעולה אינה הפיכה.", "מחק", "ביטול");

        if (!confirm)
            return;

        await RunAsync(() => _db.DeleteUserAsync(item.UserId));
    }

    internal async Task EditAsync(UserItemViewModel item)
    {
        AppSession.SelectUser(item.Model);
        await Shell.Current.GoToAsync(Routes.EditUser);
    }

    private async Task RunAsync(Func<Task<AuthResult>> action)
    {
        try
        {
            var result = await action();
            if (!result.IsSuccess)
            {
                await Shell.Current.DisplayAlertAsync("שגיאה", result.ErrorMessage, "אישור");
                return;
            }

            await LoadAsync();
        }
        catch (UnauthorizedAccessException ex)
        {
            await Shell.Current.DisplayAlertAsync("גישה נדחתה", ex.Message, "אישור");
        }
    }
}