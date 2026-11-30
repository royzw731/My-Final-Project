using System.Windows.Input;
using BasketballIQ.Helpers;
using BasketballIQ.Models;

namespace BasketballIQ.ViewModels;

public class PracticeTopicsViewModel : BaseViewModel
{
    private string _selectedDifficulty = "בינוני";

    public List<CategoryModel> Categories { get; } = SampleData.GetCategories();
    public List<string> Difficulties { get; } = new() { "קל", "בינוני", "קשה" };

    public string SelectedDifficulty
    {
        get => _selectedDifficulty;
        set => SetProperty(ref _selectedDifficulty, value);
    }

    public ICommand StartPracticeCommand { get; }

    public PracticeTopicsViewModel()
    {
        Title = "תרגול";
        StartPracticeCommand = new Command<CategoryModel>(async c =>
        {
            if (c is null) return;
            await Shell.Current.GoToAsync(
                $"{Routes.Practice}?category={Uri.EscapeDataString(c.CategoryName)}&categoryId={c.CategoryID}");
        });
    }
}