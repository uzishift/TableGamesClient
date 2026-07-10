using System.Runtime.CompilerServices;
using TableGamesClient.Configuration;
using TableGamesClient.Models;
using TableGamesClient.Services;

namespace TableGamesClient;

public partial class AuthenticationPage : ContentPage
{
    private readonly TableGamesApiClient _apiClient;
    private readonly SessionService _sessionService;
    private bool _isPageBusy;
    private bool _isLoginMode = true;
    private string _statusMessage = string.Empty;
    private Color _statusColor = Colors.ForestGreen;

    public LoginRequest LoginForm { get; } = new();
    public RegisterRequest RegisterForm { get; } = new();

    public bool IsPageBusy
    {
        get => _isPageBusy;
        set => SetProperty(ref _isPageBusy, value);
    }

    public bool IsLoginMode
    {
        get => _isLoginMode;
        set
        {
            if (SetProperty(ref _isLoginMode, value))
            {
                base.OnPropertyChanged(nameof(IsRegisterMode));
                base.OnPropertyChanged(nameof(FormTitle));
                base.OnPropertyChanged(nameof(FormSubtitle));
                StatusMessage = string.Empty;
            }
        }
    }

    public bool IsRegisterMode => !IsLoginMode;
    public string FormTitle => IsLoginMode ? "Авторизация" : "Регистрация";
    public string FormSubtitle => IsLoginMode
        ? "Войдите, чтобы перейти к каталогу и оформлению заказов."
        : "Создайте аккаунт, чтобы пользоваться магазином.";

    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    public Color StatusColor
    {
        get => _statusColor;
        set => SetProperty(ref _statusColor, value);
    }

    public AuthenticationPage(TableGamesApiClient apiClient, SessionService sessionService)
    {
        InitializeComponent();
        _apiClient = apiClient;
        _sessionService = sessionService;
        BindingContext = this;
    }

    private void OnSwitchToRegisterClicked(object? sender, EventArgs e)
    {
        IsLoginMode = false;
    }

    private void OnSwitchToLoginClicked(object? sender, EventArgs e)
    {
        IsLoginMode = true;
    }

    private async void OnLoginClicked(object? sender, EventArgs e)
    {
        try
        {
            IsPageBusy = true;
            var session = await _apiClient.LoginAsync(LoginForm, CancellationToken.None);
            StatusColor = Colors.ForestGreen;
            StatusMessage = $"Успешный вход: {session.FullName}";
            _sessionService.SignIn(session);
        }
        catch (Exception ex)
        {
            await ShowErrorAsync("Ошибка входа", ex);
        }
        finally
        {
            IsPageBusy = false;
        }
    }

    private async void OnRegisterClicked(object? sender, EventArgs e)
    {
        try
        {
            IsPageBusy = true;
            var session = await _apiClient.RegisterAsync(RegisterForm, CancellationToken.None);
            StatusColor = Colors.ForestGreen;
            StatusMessage = $"Аккаунт создан: {session.FullName}";
            _sessionService.SignIn(session);
        }
        catch (Exception ex)
        {
            await ShowErrorAsync("Ошибка регистрации", ex);
        }
        finally
        {
            IsPageBusy = false;
        }
    }

    private async void OnYandexLoginClicked(object? sender, EventArgs e)
    {
        if (AppSettings.YandexClientId.StartsWith("PUT_", StringComparison.OrdinalIgnoreCase))
        {
            await DisplayAlertAsync("Нужна настройка", "Сначала укажи Yandex ClientId в клиенте и сервере.", "Ок");
            return;
        }

        try
        {
            IsPageBusy = true;
            var authUrl =
                $"{AppSettings.YandexAuthorizeUrl}?response_type=code&client_id={Uri.EscapeDataString(AppSettings.YandexClientId)}&redirect_uri={Uri.EscapeDataString(AppSettings.YandexRedirectUri)}&scope={Uri.EscapeDataString(AppSettings.YandexScope)}&force_confirm=yes";

            var authResult = await WebAuthenticator.Default.AuthenticateAsync(
                new Uri(authUrl),
                new Uri(AppSettings.YandexRedirectUri));

            if (!authResult.Properties.TryGetValue("code", out var code) || string.IsNullOrWhiteSpace(code))
            {
                await DisplayAlertAsync("Ошибка", "Яндекс не вернул authorization code.", "Ок");
                return;
            }

            var session = await _apiClient.LoginWithYandexAsync(code, CancellationToken.None);
            StatusColor = Colors.ForestGreen;
            StatusMessage = $"Вход через Яндекс: {session.FullName}";
            _sessionService.SignIn(session);
        }
        catch (TaskCanceledException)
        {
            await ShowMessageAsync("Отмена", "Авторизация через Яндекс была отменена.");
        }
        catch (Exception ex)
        {
            await ShowErrorAsync("Ошибка", ex, "Не удалось выполнить вход через Яндекс");
        }
        finally
        {
            IsPageBusy = false;
        }
    }

    private bool SetProperty<T>(ref T backingField, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(backingField, value))
        {
            return false;
        }

        backingField = value;
        base.OnPropertyChanged(propertyName);
        return true;
    }

    private async Task ShowErrorAsync(string title, Exception ex, string? prefix = null)
    {
        var message = string.IsNullOrWhiteSpace(prefix) ? ex.Message : $"{prefix}: {ex.Message}";
        StatusColor = Colors.Firebrick;
        await ShowMessageAsync(title, message);
    }

    private async Task ShowMessageAsync(string title, string message)
    {
        StatusMessage = message;

        try
        {
            if (!MainThread.IsMainThread)
            {
                await MainThread.InvokeOnMainThreadAsync(() => ShowMessageAsync(title, message));
                return;
            }

            var hostPage = Application.Current?.Windows.FirstOrDefault()?.Page;
            if (hostPage?.Window is not null && hostPage.Handler is not null)
            {
                await hostPage.DisplayAlertAsync(title, message, "Ок");
            }
        }
        catch
        {
            StatusMessage = $"{title}: {message}";
        }
    }
}
