using Basket.Models;

namespace Basket.Dtos;

public class ShoppingCartDto
{
  public string UserName { get; set; } = default!;
  public List<ShoppingCartItem> Items { get; set; } = new();
}
