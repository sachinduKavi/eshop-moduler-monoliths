using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Shared.Behaviors;

namespace Shared.Extensions;

public static class MediatRExtensions
{
  public static IServiceCollection AddMediatRWithAssemblies(this IServiceCollection services, params Assembly[] assemblies)
  {
    services.AddMediatR(cfg =>
    {
      cfg.RegisterServicesFromAssemblies(assemblies);
      cfg.AddOpenBehavior(typeof(ValidatorBehaviour<,>));
      cfg.AddOpenBehavior(typeof(LoggingBehaviour<,>));
    });

    services.AddValidatorsFromAssemblies(assemblies);

    return services;
  }
}
