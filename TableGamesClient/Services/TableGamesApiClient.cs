using System.Net.Http.Json;
using System.Text.Json;
using TableGamesClient.Models;

namespace TableGamesClient.Services;

public class TableGamesApiClient(HttpClient httpClient)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task<IReadOnlyList<BoardGameItem>> GetGamesAsync(CancellationToken cancellationToken)
    {
        var result = await httpClient.GetFromJsonAsync<List<BoardGameItem>>("api/catalog/games", JsonOptions, cancellationToken);
        return result ?? [];
    }

    public async Task<IReadOnlyList<OrderHistoryEntry>> GetUserOrdersAsync(int appUserId, CancellationToken cancellationToken)
    {
        var result = await httpClient.GetFromJsonAsync<List<OrderHistoryEntry>>($"api/orders/user/{appUserId}", JsonOptions, cancellationToken);
        return result ?? [];
    }

    public async Task<UserSession> LoginWithYandexAsync(string code, CancellationToken cancellationToken)
    {
        var response = await httpClient.PostAsJsonAsync("api/auth/yandex", new YandexCodeAuthRequest { Code = code }, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<UserSession>(JsonOptions, cancellationToken)
            ?? throw new InvalidOperationException("Сервер не вернул пользователя после авторизации.");
    }

    public async Task<UserSession> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var response = await httpClient.PostAsJsonAsync("api/auth/login", request, cancellationToken);
        await EnsureSuccessWithServerMessageAsync(response, cancellationToken);
        return await response.Content.ReadFromJsonAsync<UserSession>(JsonOptions, cancellationToken)
            ?? throw new InvalidOperationException("Сервер не вернул пользователя после входа.");
    }

    public async Task<UserSession> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken)
    {
        var response = await httpClient.PostAsJsonAsync("api/auth/register", request, cancellationToken);
        await EnsureSuccessWithServerMessageAsync(response, cancellationToken);
        return await response.Content.ReadFromJsonAsync<UserSession>(JsonOptions, cancellationToken)
            ?? throw new InvalidOperationException("Сервер не вернул пользователя после регистрации.");
    }

    public async Task<PaymentSession> CreateSbpCartOrderAsync(CartOrderRequest request, CancellationToken cancellationToken)
    {
        var response = await httpClient.PostAsJsonAsync("api/orders/sbp/cart", request, cancellationToken);
        await EnsureSuccessWithServerMessageAsync(response, cancellationToken);
        return await response.Content.ReadFromJsonAsync<PaymentSession>(JsonOptions, cancellationToken)
            ?? throw new InvalidOperationException("Сервер не вернул данные оплаты для корзины.");
    }

    public async Task<PaymentStatusResult> CompletePaymentAsync(int paymentId, CancellationToken cancellationToken)
    {
        var response = await httpClient.PostAsync($"api/orders/payments/{paymentId}/complete", null, cancellationToken);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<PaymentStatusResult>(JsonOptions, cancellationToken)
            ?? throw new InvalidOperationException("Сервер не вернул статус оплаты.");
    }

    private static async Task EnsureSuccessWithServerMessageAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var message = await response.Content.ReadAsStringAsync(cancellationToken);
        throw new InvalidOperationException(string.IsNullOrWhiteSpace(message)
            ? $"Ошибка сервера: {(int)response.StatusCode}"
            : message);
    }
}
