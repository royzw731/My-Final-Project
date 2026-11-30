using System.Windows.Input;
using BasketballIQ.Helpers;
using BasketballIQ.Models;

namespace BasketballIQ.ViewModels;

public class TestsViewModel : BaseViewModel
{
    public List<TestModel> Tests { get; } = SampleData.GetTests();

    public ICommand StartTestCommand { get; }

    public TestsViewModel()
    {
        Title = "מבחנים";
        StartTestCommand = new Command<TestModel>(async t =>
        {
            if (t is null) return;
            await Shell.Current.GoToAsync($"{Routes.Test}?name={Uri.EscapeDataString(t.TestName)}");
        });
    }
}   