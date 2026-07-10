namespace TableGamesClient.Models;

public class CreateOrderRequest
{
    public int BoardGameId { get; set; }
    public int AppUserId { get; set; }
}
