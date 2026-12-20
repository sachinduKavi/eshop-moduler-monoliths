using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.AspNetCore.Builder;

namespace Basket;

public static class BasketModule
{
    public static IServiceCollection AddBasketModule(this IServiceCollection services, IConfiguration cofigurations) 
    {


        return services;
    }

    public static IApplicationBuilder UseBasketModule(this IApplicationBuilder builder)
    {

        return builder;
    }
}