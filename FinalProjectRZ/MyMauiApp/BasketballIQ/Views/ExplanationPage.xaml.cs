using BasketballIQ.ViewModels;

namespace BasketballIQ.Views;

public partial class ExplanationPage : ContentPage
{
    public ExplanationPage(ExplanationViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}