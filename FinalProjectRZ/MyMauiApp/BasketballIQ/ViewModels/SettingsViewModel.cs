using System.Windows.Input;
using BasketballIQ.Helpers;

namespace BasketballIQ.ViewModels;

public class SettingsViewModel : BaseViewModel
{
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

    public SettingsViewModel()
    {
        Title = "הגדרות";

        SaveDetailsCommand = new Command(async () => await SaveDetailsAsync());
        ChangePasswordCommand = new Command(async () => await ChangePasswordAsync());
        LogoutCommand = new Command(async () =>
        {
          
            await Shell.Current.GoToAsync("//" + Routes.Login);
        });
    }

    public void Refresh()
    {
        CurrentPassword = string.Empty;
        NewPassword = string.Empty;
    }

    private async Task SaveDetailsAsync()
    {
   
        await Shell.Current.DisplayAlertAsync("הגדרות", "השמירה תתווסף בהמשך", "אישור");
    }

    private async Task ChangePasswordAsync()
    {
    
        CurrentPassword = string.Empty;
        NewPassword = string.Empty;
        await Shell.Current.DisplayAlertAsync("הגדרות", "שינוי הסיסמה יתווסף בהמשך", "אישור");
    }
}