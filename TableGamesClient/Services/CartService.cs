using System.Collections.ObjectModel;
using TableGamesClient.Models;

namespace TableGamesClient.Services;

public class CartService
{
    public ObservableCollection<CartItem> Items { get; } = [];

    public event Action? Changed;

    public decimal TotalAmount => Items.Sum(x => x.TotalPrice);
    public int TotalCount => Items.Sum(x => x.Quantity);

    public void Add(BoardGameItem game)
    {
        var existing = Items.FirstOrDefault(x => x.Game.Id == game.Id);
        if (existing is null)
        {
            Items.Add(new CartItem { Game = game, Quantity = 1 });
        }
        else
        {
            existing.Quantity++;
        }

        Changed?.Invoke();
    }

    public void Increase(BoardGameItem game)
    {
        var existing = Items.FirstOrDefault(x => x.Game.Id == game.Id);
        if (existing is null)
        {
            return;
        }

        existing.Quantity++;
        Changed?.Invoke();
    }

    public void Decrease(BoardGameItem game)
    {
        var existing = Items.FirstOrDefault(x => x.Game.Id == game.Id);
        if (existing is null)
        {
            return;
        }

        existing.Quantity--;
        if (existing.Quantity <= 0)
        {
            Items.Remove(existing);
        }

        Changed?.Invoke();
    }

    public void Clear()
    {
        Items.Clear();
        Changed?.Invoke();
    }
}
