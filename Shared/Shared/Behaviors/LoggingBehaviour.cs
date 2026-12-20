using System.Diagnostics;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Shared.Behaviors;

public class LoggingBehaviour<TRequest, TResponse>(ILogger<LoggingBehaviour<TRequest, TResponse>> _logger) 
  : IPipelineBehavior<TRequest, TResponse>
  where TRequest : notnull , IRequest<TResponse>
  where TResponse : notnull
{
  public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
  {
    _logger.LogInformation("[START] Handle request={Request} - Response={Response}", typeof(TRequest).Name, request);

    var timer = new Stopwatch();
    timer.Start();

    var response = await next();

    timer.Stop();
    var timeTaken = timer.Elapsed;
    if (timeTaken.Seconds > 3) 
    {
      _logger.LogWarning("[PERFORMANCE] Handling {RequestName} took {TimeTaken} seconds", typeof(TRequest).Name, timeTaken.TotalSeconds);
    }
    else
    {
      _logger.LogInformation("[PERFORMANCE] Handled {RequestName} in {TimeTaken} seconds", typeof(TRequest).Name, timeTaken.TotalSeconds);
    }

    _logger.LogInformation("[END] Handle request={Request} - Response={Response}", typeof(TRequest).Name, response);
    return response;
  }
}
