using BasketballIQ.ViewModels;

namespace BasketballIQ.Views;

public partial class TestPage : ContentPage
{
    private readonly TestViewModel _viewModel;

    public TestPage(TestViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _viewModel.StopTimer();
    }
}