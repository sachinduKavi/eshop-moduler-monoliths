namespace Basket.Dtos;

public class ShoppingCartDto
{
  public string UserName { get; set; } = default!;
  public List<ShoppingCartItemDto> Items { get; set; } = new();
}
