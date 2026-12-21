using Basket.Data;
using Basket.Data.Repository;
using Basket.Dtos;
using Basket.Models;
using FluentValidation;
using Shared.CQRS;

namespace Basket.Features.CreateBasket;

public record CreateBasketCommand(string username, ShoppingCartDto ShoppingCart) : ICommand<CreateBasketResult>;

public record CreateBasketResult(Guid BasketId);

public class CreateBasketCommandValidator: AbstractValidator<CreateBasketCommand>
{
    public CreateBasketCommandValidator()
    {
        RuleFor(x => x.ShoppingCart).NotNull();
    }
}

public class CreateBasketHandler(IBasketRepository repository) : ICommandHandler<CreateBasketCommand, CreateBasketResult>
{
  public async Task<CreateBasketResult> Handle(CreateBasketCommand command, CancellationToken cancellationToken)
  {
    // Create basket entity from the command object 
    // Save to the database
    // Return the results
    var shoppingCart = CreateNewBasket(command.ShoppingCart);

    await repository.CreateBasket(shoppingCart, cancellationToken);

    return new CreateBasketResult(shoppingCart.Id);
  }

  private ShoppingCart CreateNewBasket(ShoppingCartDto shoppingCart)
  {
    var newBasket = ShoppingCart.Create(Guid.NewGuid(), shoppingCart.UserName);

    shoppingCart.Items.ForEach(item =>
    {
      newBasket.AddItem(item.ProductId, item.Quantity, item.Color, item.Price, item.ProductName);
    });

    return newBasket;
  }
}
