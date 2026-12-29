using BasketballIQ.ViewModels;

namespace BasketballIQ.Views;

public partial class GuestRegisterPage : ContentPage
{
    public GuestRegisterPage(GuestRegisterViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}