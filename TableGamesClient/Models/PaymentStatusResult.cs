namespace TableGamesClient.Models;

public class PaymentStatusResult
{
    public int PaymentId { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime? PaidAt { get; set; }
}
