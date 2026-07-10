using System.Collections.ObjectModel;
using System.Runtime.CompilerServices;
using TableGamesClient.Models;
using TableGamesClient.Services;

namespace TableGamesClient;

public partial class MainPage : ContentPage
{
    private readonly TableGamesApiClient _apiClient;
    private readonly SessionService _sessionService;
    private readonly CartService _cartService;
    private readonly List<BoardGameItem> _allGames = [];
    private bool _loaded;
    private bool _isPageBusy;
    private bool _isProfileLoaded;
    private string _selectedTab = "catalog";
    private BoardGameItem? _selectedGame;
    private PaymentSession? _activePayment;
    private string _paymentStatusMessage = string.Empty;

    public ObservableCollection<BoardGameItem> VisibleGames { get; } = [];
    public ObservableCollection<CartItem> CartItems { get; } = [];
    public ObservableCollection<OrderHistoryEntry> OrderHistory { get; } = [];

    public BoardGameItem? SelectedGame
    {
        get => _selectedGame;
        set
        {
            if (SetProperty(ref _selectedGame, value))
            {
                base.OnPropertyChanged(nameof(IsPreviewVisible));
            }
        }
    }

    public PaymentSession? ActivePayment
    {
        get => _activePayment;
        set
        {
            if (SetProperty(ref _activePayment, value))
            {
                base.OnPropertyChanged(nameof(IsPaymentVisible));
            }
        }
    }

    public bool IsPageBusy
    {
        get => _isPageBusy;
        set => SetProperty(ref _isPageBusy, value);
    }

    public string PaymentStatusMessage
    {
        get => _paymentStatusMessage;
        set => SetProperty(ref _paymentStatusMessage, value);
    }

    public bool IsCatalogTab => _selectedTab == "catalog";
    public bool IsCartTab => _selectedTab == "cart";
    public bool IsProfileTab => _selectedTab == "profile";
    public bool IsPreviewVisible => SelectedGame is not null;
    public bool IsPaymentVisible => ActivePayment is not null;

    public string CartSummaryText => _cartService.TotalCount == 0
        ? "Товары еще не добавлены."
        : $"В корзине {_cartService.TotalCount} шт.";

    public string CartTotalText => $"Итого: {_cartService.TotalAmount:N0} ₽";

    public string ProfileName => _sessionService.CurrentUser?.FullName ?? "Пользователь";
    public string ProfileLogin => $"@{ProfileRawLogin}";
    public string ProfileEmail => $"Почта: {ProfileRawEmail}";
    public string ProfileProvider => $"Вход через {ProfileRawProvider}";
    public string ProfileRawLogin => _sessionService.CurrentUser?.Login ?? "-";
    public string ProfileRawEmail => string.IsNullOrWhiteSpace(_sessionService.CurrentUser?.Email)
        ? "Не предоставлена Яндексом"
        : _sessionService.CurrentUser!.Email;
    public string ProfileRawProvider => _sessionService.CurrentUser?.Provider ?? "-";
    public string ProfileInitials => BuildInitials(_sessionService.CurrentUser?.FullName, _sessionService.CurrentUser?.Login);
    public string OrderHistoryCountText => $"{OrderHistory.Count} заказов";
    public string ProfileSpentText => $"{OrderHistory.Sum(x => x.TotalAmount):N0} ₽";

    public string ProfileLastOrderText => OrderHistory.Count == 0
        ? "История покупок появится после первого заказа"
        : $"Последний заказ: {OrderHistory.Max(x => x.CreatedAt).ToLocalTime():dd.MM.yyyy HH:mm}";

    public Color CatalogTabColor => IsCatalogTab ? Color.FromArgb("#F58B1F") : Color.FromArgb("#2F2F2F");
    public Color CartTabColor => IsCartTab ? Color.FromArgb("#F58B1F") : Color.FromArgb("#2F2F2F");
    public Color ProfileTabColor => IsProfileTab ? Color.FromArgb("#F58B1F") : Color.FromArgb("#2F2F2F");

    public string CatalogTabIcon => "tab_catalog_light.svg";
    public string CartTabIcon => "tab_cart_light.svg";
    public string ProfileTabIcon => "tab_profile_light.svg";

    public MainPage(TableGamesApiClient apiClient, SessionService sessionService, CartService cartService)
    {
        InitializeComponent();
        _apiClient = apiClient;
        _sessionService = sessionService;
        _cartService = cartService;
        _cartService.Changed += SyncCart;
        BindingContext = this;
        Loaded += OnLoaded;
    }

    public async Task ActivateAsync()
    {
        SyncProfile();
        SyncCart();
        await LoadProfileAsync(force: true);

        if (!_loaded)
        {
            _loaded = true;
            await LoadCatalogAsync();
            return;
        }

        if (VisibleGames.Count == 0 && !IsPageBusy)
        {
            await LoadCatalogAsync();
        }
    }

    private async void OnLoaded(object? sender, EventArgs e)
    {
        if (_loaded)
        {
            return;
        }

        await ActivateAsync();
    }

    private async Task LoadCatalogAsync()
    {
        try
        {
            IsPageBusy = true;
            var games = await _apiClient.GetGamesAsync(CancellationToken.None);
            _allGames.Clear();
            _allGames.AddRange(games);
            ResolveGameImages(_allGames);
            ApplyFilter(string.Empty);
        }
        catch (Exception ex)
        {
            await ShowAlertAsync("Ошибка", $"Не удалось загрузить каталог: {ex.Message}");
        }
        finally
        {
            IsPageBusy = false;
        }
    }

    private async Task LoadProfileAsync(bool force)
    {
        if (_sessionService.CurrentUser is null)
        {
            return;
        }

        if (_isProfileLoaded && !force)
        {
            return;
        }

        try
        {
            var orders = await _apiClient.GetUserOrdersAsync(_sessionService.CurrentUser.AppUserId, CancellationToken.None);
            OrderHistory.Clear();
            foreach (var order in orders)
            {
                OrderHistory.Add(order);
            }

            _isProfileLoaded = true;
            RaiseProfileStatsChanged();
        }
        catch
        {
            OrderHistory.Clear();
            RaiseProfileStatsChanged();
        }
    }

    private void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
    {
        ApplyFilter(e.NewTextValue);
    }

    private void ApplyFilter(string? searchText)
    {
        var normalized = (searchText ?? string.Empty).Trim();
        var filtered = string.IsNullOrWhiteSpace(normalized)
            ? _allGames
            : _allGames.Where(x =>
                x.Title.Contains(normalized, StringComparison.OrdinalIgnoreCase) ||
                x.Category.Contains(normalized, StringComparison.OrdinalIgnoreCase) ||
                x.Publisher.Contains(normalized, StringComparison.OrdinalIgnoreCase))
            .ToList();

        VisibleGames.Clear();
        foreach (var game in filtered)
        {
            VisibleGames.Add(game);
        }
    }

    private void OnGameCardTapped(object? sender, TappedEventArgs e)
    {
        if (e.Parameter is BoardGameItem game)
        {
            SelectedGame = game;
        }
    }

    private async void OnAddToCartClicked(object? sender, EventArgs e)
    {
        if (SelectedGame is null)
        {
            return;
        }

        _cartService.Add(SelectedGame);
        await ShowAlertAsync("Добавлено", $"Игра \"{SelectedGame.Title}\" добавлена в корзину.");
        SelectedGame = null;
        SetTab("cart");
    }

    private void OnClosePreviewClicked(object? sender, EventArgs e)
    {
        SelectedGame = null;
    }

    private void OnClosePaymentClicked(object? sender, EventArgs e)
    {
        ActivePayment = null;
        PaymentStatusMessage = string.Empty;
    }

    private void OnCatalogTabClicked(object? sender, TappedEventArgs e)
    {
        SetTab("catalog");
    }

    private void OnCartTabClicked(object? sender, TappedEventArgs e)
    {
        SetTab("cart");
    }

    private void OnProfileTabClicked(object? sender, TappedEventArgs e)
    {
        SetTab("profile");
        _ = LoadProfileAsync(force: false);
    }

    private async void OnCheckoutClicked(object? sender, EventArgs e)
    {
        if (_cartService.TotalCount == 0 || _sessionService.CurrentUser is null)
        {
            await ShowAlertAsync("Корзина пуста", "Сначала добавьте товары в корзину.");
            return;
        }

        try
        {
            IsPageBusy = true;
            ActivePayment = await _apiClient.CreateSbpCartOrderAsync(new CartOrderRequest
            {
                AppUserId = _sessionService.CurrentUser.AppUserId,
                Items = _cartService.Items.Select(x => new CartOrderItemRequest
                {
                    BoardGameId = x.Game.Id,
                    Quantity = x.Quantity
                }).ToList()
            }, CancellationToken.None);

            PaymentStatusMessage = "Заказ создан. Отсканируйте QR-код или откройте ссылку оплаты.";
        }
        catch (Exception ex)
        {
            await ShowAlertAsync("Ошибка", $"Не удалось создать платеж: {ex.Message}");
        }
        finally
        {
            IsPageBusy = false;
        }
    }

    private void OnIncreaseCartItemClicked(object? sender, EventArgs e)
    {
        if (sender is Button button && int.TryParse(button.CommandParameter?.ToString(), out var id))
        {
            var game = _allGames.FirstOrDefault(x => x.Id == id);
            if (game is not null)
            {
                _cartService.Increase(game);
            }
        }
    }

    private void OnDecreaseCartItemClicked(object? sender, EventArgs e)
    {
        if (sender is Button button && int.TryParse(button.CommandParameter?.ToString(), out var id))
        {
            var game = _allGames.FirstOrDefault(x => x.Id == id);
            if (game is not null)
            {
                _cartService.Decrease(game);
            }
        }
    }

    private async void OnOpenPaymentLinkClicked(object? sender, EventArgs e)
    {
        if (ActivePayment is null || string.IsNullOrWhiteSpace(ActivePayment.PaymentLink))
        {
            return;
        }

        await Launcher.Default.OpenAsync(new Uri(ActivePayment.PaymentLink));
    }

    private async void OnConfirmPaymentClicked(object? sender, EventArgs e)
    {
        if (ActivePayment is null)
        {
            return;
        }

        try
        {
            IsPageBusy = true;
            var result = await _apiClient.CompletePaymentAsync(ActivePayment.PaymentId, CancellationToken.None);
            ActivePayment.Status = result.Status;
            PaymentStatusMessage = $"Оплата подтверждена. Статус: {result.Status}.";
            _cartService.Clear();
            await LoadProfileAsync(force: true);
            ActivePayment = null;
            PaymentStatusMessage = string.Empty;
            SetTab("profile");
        }
        catch (Exception ex)
        {
            await ShowAlertAsync("Ошибка", $"Не удалось подтвердить платеж: {ex.Message}");
        }
        finally
        {
            IsPageBusy = false;
        }
    }

    private void SetTab(string tab)
    {
        _selectedTab = tab;
        base.OnPropertyChanged(nameof(IsCatalogTab));
        base.OnPropertyChanged(nameof(IsCartTab));
        base.OnPropertyChanged(nameof(IsProfileTab));
        base.OnPropertyChanged(nameof(CatalogTabColor));
        base.OnPropertyChanged(nameof(CartTabColor));
        base.OnPropertyChanged(nameof(ProfileTabColor));
        base.OnPropertyChanged(nameof(CatalogTabIcon));
        base.OnPropertyChanged(nameof(CartTabIcon));
        base.OnPropertyChanged(nameof(ProfileTabIcon));
    }

    private void SyncCart()
    {
        CartItems.Clear();
        foreach (var item in _cartService.Items)
        {
            CartItems.Add(item);
        }

        base.OnPropertyChanged(nameof(CartSummaryText));
        base.OnPropertyChanged(nameof(CartTotalText));
    }

    private void SyncProfile()
    {
        base.OnPropertyChanged(nameof(ProfileName));
        base.OnPropertyChanged(nameof(ProfileLogin));
        base.OnPropertyChanged(nameof(ProfileEmail));
        base.OnPropertyChanged(nameof(ProfileProvider));
        base.OnPropertyChanged(nameof(ProfileRawLogin));
        base.OnPropertyChanged(nameof(ProfileRawEmail));
        base.OnPropertyChanged(nameof(ProfileRawProvider));
        base.OnPropertyChanged(nameof(ProfileInitials));
    }

    private void RaiseProfileStatsChanged()
    {
        base.OnPropertyChanged(nameof(OrderHistoryCountText));
        base.OnPropertyChanged(nameof(ProfileSpentText));
        base.OnPropertyChanged(nameof(ProfileLastOrderText));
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

    private static void ResolveGameImages(IEnumerable<BoardGameItem> games)
    {
        foreach (var game in games)
        {
            game.ImageSource = $"game_{game.Id}.png";
        }
    }

    private static string BuildInitials(string? fullName, string? login)
    {
        var source = string.IsNullOrWhiteSpace(fullName) ? login ?? "U" : fullName;
        var parts = source.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        if (parts.Length == 0)
        {
            return "U";
        }

        if (parts.Length == 1)
        {
            return parts[0][..1].ToUpperInvariant();
        }

        return string.Concat(parts[0][0], parts[1][0]).ToUpperInvariant();
    }

    private async Task ShowAlertAsync(string title, string message)
    {
        var page = Application.Current?.Windows.FirstOrDefault()?.Page ?? this;
        if (page is not null)
        {
            await page.DisplayAlertAsync(title, message, "Ок");
        }
    }
}
