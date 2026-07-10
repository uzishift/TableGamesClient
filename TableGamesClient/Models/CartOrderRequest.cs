namespace TableGamesClient.Models;

public class CartOrderRequest
{
    public int AppUserId { get; set; }
    public List<CartOrderItemRequest> Items { get; set; } = [];
}
