namespace TableGamesClient.Models;

public class OrderHistoryEntry
{
    public int OrderId { get; set; }
    public DateTime CreatedAt { get; set; }
    public string Status { get; set; } = string.Empty;
    public string PaymentStatus { get; set; } = string.Empty;
    public string PaymentMethod { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public List<OrderHistoryItem> Items { get; set; } = [];

    public string OrderTitle => $"Заказ №{OrderId}";
    public string CreatedAtText => CreatedAt.ToLocalTime().ToString("dd.MM.yyyy HH:mm");
    public string TotalAmountText => $"{TotalAmount:N0} ₽";
    public string StatusText => $"{Status} • {PaymentMethod} • {PaymentStatus}";
}
