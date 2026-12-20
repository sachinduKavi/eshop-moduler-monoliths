using System;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Shared.Exception.Handler;

public class CustomExceptionHandler(ILogger<CustomExceptionHandler> _logger) : IExceptionHandler
{
  public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, System.Exception exception, CancellationToken cancellationToken)
  {
    _logger.LogError(exception, "An error occurred while processing the request.");
    return false;
  }


  public async ValueTask HandleAsync(HttpContext httpContext, System.Exception exception, CancellationToken cancellationToken)
  {
    httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
    httpContext.Response.ContentType = "application/json";

    var errorResponse = new
    {
        Message = "An unexpected error occurred.",
        Details = exception.Message
    };

    await httpContext.Response.WriteAsJsonAsync(errorResponse, cancellationToken);
  }
}
