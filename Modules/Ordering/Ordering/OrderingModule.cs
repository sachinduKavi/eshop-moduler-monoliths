using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Ordering
{
    public static class OrderingModule
    {
        public static IServiceCollection AddOrderingModule(this IServiceCollection services, IConfiguration cofigurations) {
            return services;
        }

        public static IApplicationBuilder UseOrderingModule(this IApplicationBuilder builder) 
        {
            return builder;
        }
    }
}
