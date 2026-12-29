using System.Windows.Input;
using BasketballIQ.Models;

namespace BasketballIQ.ViewModels;

public class UserItemViewModel : BaseViewModel
{
    private readonly AdminUsersViewModel _owner;

    public UserItemViewModel(User model, AdminUsersViewModel owner)
    {
        Model = model;
        _owner = owner;

        ToggleBlockCommand = new Command(async () => await _owner.ToggleBlockAsync(this));
        ToggleAdminCommand = new Command(async () => await _owner.ToggleAdminAsync(this));
        DeleteCommand = new Command(async () => await _owner.DeleteAsync(this));
        EditCommand = new Command(async () => await _owner.EditAsync(this));
    }

    public User Model { get; }
    public int UserId => Model.UserID;
    public string FullName => Model.FullName;
    public string Username => Model.Username;
    public string Email => Model.Email;
    public string Role => Model.Role;
    public bool IsBlocked => Model.IsBlocked;
    public bool IsAdmin => Model.Role == UserRoles.Admin;
    public bool IsSelf => AppSession.CurrentUser?.UserID == Model.UserID;
    public bool CanManage => !IsSelf;
    public string RoleText => Model.RoleDisplayName;
    public string StatusText => Model.StatusText;
    public string BlockButtonText => IsBlocked ? "שחרור חסימה" : "חסום";
    public string AdminButtonText => IsAdmin ? "הסר מנהל" : "הפוך למנהל";

    public ICommand ToggleBlockCommand { get; }
    public ICommand ToggleAdminCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand EditCommand { get; }
}