namespace TableGamesClient.Models;

public class BoardGameItem
{
    public int Id { get; set; }
    public string Article { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Publisher { get; set; } = string.Empty;
    public string ShortDescription { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int AgeRating { get; set; }
    public int MinPlayers { get; set; }
    public int MaxPlayers { get; set; }
    public int DurationMinutes { get; set; }
    public int ReleaseYear { get; set; }
    public double Rating { get; set; }
    public int StockQuantity { get; set; }
    public string AccentColor { get; set; } = "#5B6C7D";
    public bool IsFeatured { get; set; }

    public string ImageSource { get; set; } = "boardgame_cover.svg";
    public string PriceText => $"{Price:N0} ₽";
    public string PlayersText => $"{MinPlayers}-{MaxPlayers} игрока";
    public string MetaText => $"{PlayersText} • {DurationMinutes} мин • {AgeRating}+";
    public string StockText => StockQuantity > 0 ? $"В наличии: {StockQuantity}" : "Нет в наличии";
    public string FeatureText => IsFeatured ? "Хит" : Category;
    public Color AccentBrush => Color.FromArgb(AccentColor);
}
