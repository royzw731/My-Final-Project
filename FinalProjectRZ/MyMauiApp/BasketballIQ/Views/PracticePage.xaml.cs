using BasketballIQ.ViewModels;

namespace BasketballIQ.Views;

public partial class PracticePage : ContentPage
{
    public PracticePage(PracticeViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}