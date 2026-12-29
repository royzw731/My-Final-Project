using BasketballIQ.Services;
using BasketballIQ.ViewModels;
using BasketballIQ.Views;

namespace BasketballIQ;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();

        builder.Services.AddSingleton<IDatabaseService, SQLiteDatabaseService>();

        builder.Services.AddTransient<SplashViewModel>();
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<RegisterViewModel>();
        builder.Services.AddTransient<GuestRegisterViewModel>();
        builder.Services.AddTransient<GuestHomeViewModel>();
        builder.Services.AddTransient<HomeViewModel>();
        builder.Services.AddTransient<RulesViewModel>();
        builder.Services.AddTransient<PracticeTopicsViewModel>();
        builder.Services.AddTransient<PracticeViewModel>();
        builder.Services.AddTransient<ExplanationViewModel>();
        builder.Services.AddTransient<TestsViewModel>();
        builder.Services.AddTransient<TestViewModel>();
        builder.Services.AddTransient<ResultsViewModel>();
        builder.Services.AddTransient<ProgressViewModel>();
        builder.Services.AddTransient<VideosViewModel>();
        builder.Services.AddTransient<ProfileViewModel>();
        builder.Services.AddTransient<AdminUsersViewModel>();
        builder.Services.AddTransient<EditUserViewModel>();

        builder.Services.AddTransient<SplashPage>();
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<RegisterPage>();
        builder.Services.AddTransient<GuestRegisterPage>();
        builder.Services.AddTransient<GuestHomePage>();
        builder.Services.AddTransient<HomePage>();
        builder.Services.AddTransient<RulesPage>();
        builder.Services.AddTransient<PracticeTopicsPage>();
        builder.Services.AddTransient<PracticePage>();
        builder.Services.AddTransient<ExplanationPage>();
        builder.Services.AddTransient<TestsPage>();
        builder.Services.AddTransient<TestPage>();
        builder.Services.AddTransient<ResultsPage>();
        builder.Services.AddTransient<ProgressPage>();
        builder.Services.AddTransient<VideosPage>();
        builder.Services.AddTransient<ProfilePage>();
        builder.Services.AddTransient<AdminUsersPage>();
        builder.Services.AddTransient<EditUserPage>();

        return builder.Build();
    }
}