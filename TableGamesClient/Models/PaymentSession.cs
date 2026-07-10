namespace TableGamesClient.Models;

public class PaymentSession
{
    public int OrderId { get; set; }
    public int PaymentId { get; set; }
    public string GameTitle { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Status { get; set; } = string.Empty;
    public string PaymentMethod { get; set; } = string.Empty;
    public string PaymentLink { get; set; } = string.Empty;
    public string PaymentInstruction { get; set; } = string.Empty;
    public string QrPayload { get; set; } = string.Empty;
    public string QrCodeBase64 { get; set; } = string.Empty;
    public ImageSource? QrCodeImageSource =>
        string.IsNullOrWhiteSpace(QrCodeBase64)
            ? null
            : ImageSource.FromStream(() => new MemoryStream(Convert.FromBase64String(QrCodeBase64)));

    public string AmountText => $"{Amount:N0} ₽";
}
