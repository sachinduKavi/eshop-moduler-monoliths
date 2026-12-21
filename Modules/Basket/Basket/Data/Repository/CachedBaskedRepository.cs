using System;
using System.Text.Json;
using Basket.Models;
using Microsoft.Extensions.Caching.Distributed;

namespace Basket.Data.Repository;

public class CachedBaskedRepository(IBasketRepository repository, IDistributedCache cache) : IBasketRepository
{
  public async Task<ShoppingCart> CreateBasket(ShoppingCart basket, CancellationToken cancellationToken = default)
  {
    return await repository.CreateBasket(basket, cancellationToken);
  }

  public async Task<bool> DeleteBasket(string username, CancellationToken cancellationToken = default)
  {
    await repository.DeleteBasket(username, cancellationToken);
    await cache.RemoveAsync(username, cancellationToken);

    return true;
  }

  public async Task<ShoppingCart> GetBasket(string username, bool asNoTracking = true, CancellationToken cancellationToken = default)
  {
    if (!asNoTracking)
    {
      return await repository.GetBasket(username, asNoTracking, cancellationToken);
    }

    var cacheBasket = await cache.GetStringAsync(username, cancellationToken);
    if(!string.IsNullOrEmpty(cacheBasket))
      return JsonSerializer.Deserialize<ShoppingCart>(cacheBasket)!;
    
    var basket = await repository.GetBasket(username, asNoTracking, cancellationToken);
    await cache.SetStringAsync(username, JsonSerializer.Serialize(basket), cancellationToken); 

    return basket;
    
  }

  public async Task<int> SaveChangesAsync(string? username = null, CancellationToken cancellationToken = default)
  {
    if (!string.IsNullOrEmpty(username))
    {
      await cache.RemoveAsync(username, cancellationToken);
    }
    return await repository.SaveChangesAsync(username, cancellationToken);
  }
}
