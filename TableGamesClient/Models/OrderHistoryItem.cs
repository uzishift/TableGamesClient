namespace TableGamesClient.Models;

public class OrderHistoryItem
{
    public string Title { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }

    public string SummaryText => $"{Quantity} шт. × {UnitPrice:N0} ₽";
}
