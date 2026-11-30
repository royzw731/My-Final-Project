using BasketballIQ.ViewModels;

namespace BasketballIQ.Views;

public partial class PracticeTopicsPage : ContentPage
{
    public PracticeTopicsPage(PracticeTopicsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}