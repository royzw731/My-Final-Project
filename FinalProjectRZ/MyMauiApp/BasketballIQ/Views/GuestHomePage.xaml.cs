using BasketballIQ.ViewModels;

namespace BasketballIQ.Views;

public partial class GuestHomePage : ContentPage
{
    private readonly GuestHomeViewModel _viewModel;

    public GuestHomePage(GuestHomeViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.Refresh();
    }
}