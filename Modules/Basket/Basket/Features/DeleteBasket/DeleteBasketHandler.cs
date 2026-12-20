using System.Data.Common;
using System.Windows.Input;
using Basket.Data;
using Microsoft.EntityFrameworkCore;
using Shared.CQRS;

namespace Basket.Features.DeleteBasket;

public record DeleteBasketCommand(string UserName): ICommand<DeleteBasketResult>;

public record DeleteBasketResult(bool IsDeleted);
public class DeleteBasketHandler(BasketDbContext dbContext) : ICommandHandler<DeleteBasketCommand, DeleteBasketResult>
{
  public async Task<DeleteBasketResult> Handle(DeleteBasketCommand command, CancellationToken cancellationToken)
  {
    // Delete basket entity object
    // Save to the database
    // Return the results

    var basket = await dbContext.ShoppingCarts.FirstOrDefaultAsync(x => x.UserName == command.UserName, cancellationToken)
        ?? throw new InvalidOperationException($"Basket for user {command.UserName} not found.");

    dbContext.ShoppingCarts.Remove(basket);
    await dbContext.SaveChangesAsync(cancellationToken);

    return new DeleteBasketResult(true);
  }
}
