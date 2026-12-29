using BasketballIQ.ViewModels;

namespace BasketballIQ.Views;

public partial class EditUserPage : ContentPage
{
    private readonly EditUserViewModel _viewModel;

    public EditUserPage(EditUserViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _viewModel.Load();
    }
}