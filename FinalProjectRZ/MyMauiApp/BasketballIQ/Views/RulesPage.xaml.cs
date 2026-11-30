using BasketballIQ.ViewModels;

namespace BasketballIQ.Views;

public partial class RulesPage : ContentPage
{
    public RulesPage(RulesViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}