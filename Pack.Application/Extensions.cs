using Microsoft.Extensions.DependencyInjection;
using Pack.Domain.Factories;
using Pack.Domain.Policies;
using Pack.Shared;
using Pack.Shared.Commands;
using Pack.Shared.Queries;

namespace Pack.Application;

public static class Extensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddCommands();
        services.AddSingleton<IPackingListFactory, PackingListFactory>();
        
        
        services.Scan(s => s.FromAssemblies(typeof(IPackingItemsPolicy).Assembly)
            .AddClasses(c => c.AssignableTo<IPackingItemsPolicy>())
            .AsImplementedInterfaces()
            .WithSingletonLifetime());
        
        return services;
    }
}