using System.Data.Common;
using System.Windows.Input;
using Basket.Data;
using Basket.Data.Repository;
using Microsoft.EntityFrameworkCore;
using Shared.CQRS;

namespace Basket.Features.DeleteBasket;

public record DeleteBasketCommand(string UserName): ICommand<DeleteBasketResult>;

public record DeleteBasketResult(bool IsDeleted);
public class DeleteBasketHandler(IBasketRepository repository) : ICommandHandler<DeleteBasketCommand, DeleteBasketResult>
{
  public async Task<DeleteBasketResult> Handle(DeleteBasketCommand command, CancellationToken cancellationToken)
  {
    // Delete basket entity object
    // Save to the database
    // Return the results

    await repository.DeleteBasket(command.UserName, cancellationToken);

    return new DeleteBasketResult(true);
  }
}
