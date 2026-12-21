using Basket.Dtos;
using Basket.Models;
using Carter;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Basket.Features.CreateBasket;

public record CreateBasketRequest(string UserName, List<ShoppingCartItem> Items);

public record CreateBasketResponse(Guid basketId);

public class CreateBasketEndpoint : ICarterModule
{
  public void AddRoutes(IEndpointRouteBuilder app)
  {
    app.MapPost("/basket/{username}", async (string username, ShoppingCartDto shoppingCartDto, ISender sender) =>
    {
      var result = await sender.Send(new CreateBasketCommand(username, shoppingCartDto));
      return Results.Created($"/basket/{username}", new CreateBasketResponse(result.BasketId));
    })
    .WithName("CreateBasket")
    .Produces(StatusCodes.Status201Created)
    .ProducesProblem(StatusCodes.Status400BadRequest);
  }
}
