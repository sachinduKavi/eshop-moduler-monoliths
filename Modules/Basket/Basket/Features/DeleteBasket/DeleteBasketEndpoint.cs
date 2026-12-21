using Carter;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Basket.Features.DeleteBasket;

public record DeleteBasketRequest();

public record DeleteBasketResponse(bool IsDeleted);

public class DeleteBasketEndpoint : ICarterModule
{
  public void AddRoutes(IEndpointRouteBuilder app)
  {
    app.MapDelete("/basket/{username}", async (string username, ISender sender) =>
    {
      var result = await sender.Send(new DeleteBasketCommand(username));
      return Results.Ok(new DeleteBasketResponse(result.IsDeleted));
    });
  }
}
