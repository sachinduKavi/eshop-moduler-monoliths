using Basket.Models;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace Basket.Data.Repository;

public class BasketRepository(BasketDbContext context) : IBasketRepository
{
  public async Task<ShoppingCart> CreateBasket(ShoppingCart basket, CancellationToken cancellationToken = default)
  {
    context.ShoppingCarts.Add(basket);
    await context.SaveChangesAsync(cancellationToken);
    return basket;
  }

  public async Task<bool> DeleteBasket(string username, CancellationToken cancellationToken = default)
  {
    var basket = await GetBasket(username, false, cancellationToken);
    context.ShoppingCarts.Remove(basket);
    await context.SaveChangesAsync(cancellationToken);

    return true;
  }

  public async Task<ShoppingCart> GetBasket(string username, bool asNoTracking = true, CancellationToken cancellationToken = default)
  {
    var query = context.ShoppingCarts
        .Include(cart => cart.Items)
        .Where(cart => cart.UserName == username);
        
    if (asNoTracking)
    {
      query = query.AsNoTracking();
    }

    return await query.FirstOrDefaultAsync(cancellationToken)
         ?? throw new InvalidOperationException($"Shopping cart for user '{username}' not found.");
  }

  public async Task<int> SaveChangesAsync(string? username = null, CancellationToken cancellationToken = default)
  {
    return await context.SaveChangesAsync(cancellationToken);
  }
}
