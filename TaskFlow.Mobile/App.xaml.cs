using HorusStudio.Maui.MaterialDesignControls;
using TaskFlow.Mobile.Models;
using TaskFlow.Mobile.Views;

namespace TaskFlow.Mobile;

public partial class App : Application
{
    private readonly IServiceProvider _serviceProvider;
    private Window? _window;

    public App(IServiceProvider serviceProvider)
    {
        InitializeComponent();
        MaterialDesignControls.InitializeComponents();

        _serviceProvider = serviceProvider;
        CurrentUser.UserChanged += OnUserChanged;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        _window = new Window(CreateRootPage());
        return _window;
    }

    private void OnUserChanged(object? sender, EventArgs e)
    {
        MainThread.BeginInvokeOnMainThread(() =>
        {
            if (_window is not null)
            {
                _window.Page = CreateRootPage();
            }
        });
    }

    private Page CreateRootPage()
    {
        return CurrentUser.IsLoggedIn
            ? _serviceProvider.GetRequiredService<AppShell>()
            : new NavigationPage(_serviceProvider.GetRequiredService<LoginPage>());
    }
}
