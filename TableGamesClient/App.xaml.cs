using Microsoft.Extensions.DependencyInjection;
using TableGamesClient.Services;

namespace TableGamesClient;

public partial class App : Application
{
    private readonly IServiceProvider _serviceProvider;
    private readonly SessionService _sessionService;
    private NavigationPage? _navigationPage;

    public App(IServiceProvider serviceProvider, SessionService sessionService)
    {
        InitializeComponent();
        _serviceProvider = serviceProvider;
        _sessionService = sessionService;
        _sessionService.SignedIn += OnSignedIn;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var authenticationPage = _serviceProvider.GetRequiredService<AuthenticationPage>();
        NavigationPage.SetHasNavigationBar(authenticationPage, false);
        _navigationPage = new NavigationPage(authenticationPage);
        return new Window(_navigationPage);
    }

    private void OnSignedIn(Models.UserSession session)
    {
        if (_navigationPage is null)
        {
            return;
        }

        MainThread.BeginInvokeOnMainThread(async () =>
        {
            var mainPage = _serviceProvider.GetRequiredService<MainPage>();
            await mainPage.ActivateAsync();
            NavigationPage.SetHasBackButton(mainPage, false);
            NavigationPage.SetHasNavigationBar(mainPage, false);

            await _navigationPage.PushAsync(mainPage, false);

            var pages = _navigationPage.Navigation.NavigationStack.ToList();
            foreach (var page in pages.Where(x => x is AuthenticationPage))
            {
                _navigationPage.Navigation.RemovePage(page);
            }
        });
    }
}
