namespace TableGamesClient.Models;

public class CartItem
{
    public BoardGameItem Game { get; set; } = new();
    public int Quantity { get; set; } = 1;

    public decimal TotalPrice => Game.Price * Quantity;
    public string TotalPriceText => $"{TotalPrice:N0} ₽";
}
