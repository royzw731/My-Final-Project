using BasketballIQ.ViewModels;

namespace BasketballIQ.Views;

public partial class TestsPage : ContentPage
{
    public TestsPage(TestsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}