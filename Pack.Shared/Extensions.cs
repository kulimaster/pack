using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Pack.Shared.Exceptions;
using Pack.Shared.Services;

namespace Pack.Shared;

public static class Extensions
{
    public static IServiceCollection AddShared(this IServiceCollection services)
    {
        //services.AddHostedService<AppInitializer>();
        services.AddScoped<ExceptionMiddleware>();
        return services;
    }
    
    public static IApplicationBuilder UseShared(this IApplicationBuilder services)
    {
        services.UseMiddleware<ExceptionMiddleware>();
        return services;
    }
}