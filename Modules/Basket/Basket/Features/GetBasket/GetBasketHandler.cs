using System.Windows.Input;
using Basket.Data;
using Basket.Data.Repository;
using Basket.Dtos;
using Mapster;
using Microsoft.EntityFrameworkCore;
using Shared.CQRS;

namespace Basket.Features.GetBaskets;


public record GetBasketQuery(string UserName): IQuery<GetBasketResult>;

public record GetBasketResult(ShoppingCartDto ShoppingCartDto);
public class GetBasketHandler(IBasketRepository repository) : IQueryHandler<GetBasketQuery, GetBasketResult>
{
  public async Task<GetBasketResult> Handle(GetBasketQuery request, CancellationToken cancellationToken)
  {
    // Get the shopping cart for the specified user from the database 
    // Object adptation to the ShoppingCartDto
    var shoppingCart = await repository.GetBasket(request.UserName, false, cancellationToken: cancellationToken);

    var shoppingCartDto = shoppingCart.Adapt<ShoppingCartDto>();
    return new GetBasketResult(shoppingCartDto);
  }
}
