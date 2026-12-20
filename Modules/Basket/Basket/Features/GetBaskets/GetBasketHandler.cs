using System.Windows.Input;
using Basket.Dtos;
using Shared.CQRS;

namespace Basket.Features.GetBaskets;


public record GetBasketQuery(string UserName): IQuery<GetBasketResult>;

public record GetBasketResult(ShoppingCartDto ShoppingCartDto);
public class GetBasketHandler : IQueryHandler<GetBasketQuery, GetBasketResult>
{
  public Task<GetBasketResult> Handle(GetBasketQuery request, CancellationToken cancellationToken)
  {
    throw new NotImplementedException();
  }
}
