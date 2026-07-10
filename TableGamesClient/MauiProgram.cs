using Microsoft.Extensions.Logging;
using TableGamesClient.Configuration;
using TableGamesClient.Services;

namespace TableGamesClient;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services.AddSingleton(_ => new HttpClient
        {
            BaseAddress = new Uri(AppSettings.GetApiBaseUrl())
        });
        builder.Services.AddSingleton<SessionService>();
        builder.Services.AddSingleton<CartService>();
        builder.Services.AddSingleton<TableGamesApiClient>();
        builder.Services.AddTransient<AuthenticationPage>();
        builder.Services.AddTransient<MainPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
