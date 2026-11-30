using System.Windows.Input;
using BasketballIQ.Helpers;
using BasketballIQ.Models;

namespace BasketballIQ.ViewModels;

public class RulesViewModel : BaseViewModel
{
    private readonly Dictionary<int, string> _content = SampleData.GetRulesContent();
    private CategoryModel? _selectedCategory;
    private string _rulesContent = string.Empty;

    public List<CategoryModel> Categories { get; } = SampleData.GetCategories();

    public CategoryModel? SelectedCategory
    {
        get => _selectedCategory;
        set
        {
            if (SetProperty(ref _selectedCategory, value))
                LoadRules();
        }
    }

    public string RulesContent
    {
        get => _rulesContent;
        set => SetProperty(ref _rulesContent, value);
    }

    public ICommand SelectCategoryCommand { get; }

    public RulesViewModel()
    {
        Title = "חוקת הכדורסל";
        SelectCategoryCommand = new Command<CategoryModel>(c => SelectedCategory = c);
        SelectedCategory = Categories.First();
    }

    private void LoadRules()
    {
        RulesContent = SelectedCategory is not null && _content.TryGetValue(SelectedCategory.CategoryID, out var text)
            ? text
            : string.Empty;
    }
}