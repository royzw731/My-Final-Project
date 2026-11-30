using BasketballIQ.ViewModels;

namespace BasketballIQ.Views;

public partial class VideosPage : ContentPage
{
    public VideosPage(VideosViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}