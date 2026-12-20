using System;
using System.Runtime.Serialization;
using Shared.DDD;

namespace Basket.Models;

public class ShoppingCart: Aggregrate<Guid>
{
  public string UserName { get; set; } = default!;
  private readonly List<ShoppingCartItem> _items = new();
  public IReadOnlyCollection<ShoppingCartItem> Items => _items.AsReadOnly();
  public decimal TotalPrice => _items.Sum(x => x.Price * x.Quantity);

  public static ShoppingCart Create(Guid id, string username)
  {
    return new ShoppingCart()
    {
      Id = id,
      UserName = username
    };
  }

  public void AddItem(Guid productId, int quantity, string color, decimal price, string productName)
  {
    var exitingItem = _items.FirstOrDefault(x => x.ProductId == productId && x.Color == color);
    if (exitingItem != null)
    {
      exitingItem.Quantity += quantity;
    }
    else
    {
      var newItem = new ShoppingCartItem(productId, quantity, color, price, productName);
      _items.Add(newItem);
    }
  }

  public void RemoveItem(Guid productId, string color)
  {
    var existingItem = _items.FirstOrDefault(x => x.ProductId == productId && x.Color == color);
    if (existingItem != null)
    {
      _items.Remove(existingItem);
    }
  }
}
