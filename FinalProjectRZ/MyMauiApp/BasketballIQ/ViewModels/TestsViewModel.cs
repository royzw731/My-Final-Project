using System.Windows.Input;
using BasketballIQ.Helpers;
using BasketballIQ.Models;
using BasketballIQ.Services;

namespace BasketballIQ.ViewModels;

public class TestsViewModel : BaseViewModel
{
    private readonly IDatabaseService _db;
    private List<TestModel> _tests = new();

    public List<TestModel> Tests { get => _tests; private set => SetProperty(ref _tests, value); }

    public ICommand StartTestCommand { get; }

    public TestsViewModel(IDatabaseService db)
    {
        _db = db;
        Title = "מבחנים";

        StartTestCommand = new Command<TestModel>(async t =>
        {
            if (t is null) return;
            await Shell.Current.GoToAsync(
                $"{Routes.Test}?testId={t.TestID}&name={Uri.EscapeDataString(t.TestName)}");
        });

        _ = LoadTestsAsync();
    }

    private async Task LoadTestsAsync()
    {
        Tests = await _db.GetTestsAsync();
    }
}