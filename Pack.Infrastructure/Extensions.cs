using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pack.Application.Services;
using Pack.Infrastructure.EF;
using Pack.Infrastructure.EF.Options;
using Pack.Infrastructure.Logging;
using Pack.Infrastructure.Services;
using Pack.Shared.Abstractions.Commands;
using Pack.Shared.Options;
using Pack.Shared.Queries;

namespace Pack.Infrastructure;

public static class Extensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddPostgres(configuration);
        services.AddQueries();
        services.AddSingleton<IWeatherService, DumbWeatherServices>();
        
        services.TryDecorate(typeof(ICommandHandler<>), typeof(LoggingCommandHandlerDecorator<>));
        
        return services;
    }
}