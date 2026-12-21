using Basket.Dtos;
using Carter;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Basket.Features.GetBaskets;


public record GetBasketRequest();

public record GetBasketResponse(ShoppingCartDto Baskets);

public class GetBasketEndpoints : ICarterModule
{
  public void AddRoutes(IEndpointRouteBuilder app)
  {
    app.MapGet("/basket/{username}", async (string username, ISender sender) => {
      var result = await sender.Send(new GetBasketQuery(username))
        ?? throw new InvalidOperationException($"Shopping cart for user '{username}' not found.");

      return Results.Ok(new GetBasketResponse(result.ShoppingCartDto));
    });
  }
}
