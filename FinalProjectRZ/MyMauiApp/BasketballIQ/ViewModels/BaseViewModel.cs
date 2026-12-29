using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using BasketballIQ.Helpers;
using BasketballIQ.Models;

namespace BasketballIQ.ViewModels;

public abstract class BaseViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    private string _title = string.Empty;

    public string Title
    {
        get => _title;
        set => SetProperty(ref _title, value);
    }

    public ICommand HomeCommand { get; } = new Command(async () =>
        await Shell.Current.GoToAsync("//" + (AppSession.CanUseLearning ? Routes.Home : Routes.GuestHome)));

    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return false;

        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}