using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Pack.Application.Services;
using Pack.Domain.Repositories;
using Pack.Infrastructure.EF.Contexts;
using Pack.Infrastructure.EF.Options;
using Pack.Infrastructure.EF.Repositories;
using Pack.Infrastructure.EF.Services;
using Pack.Shared.Options;

namespace Pack.Infrastructure.EF;

internal static class Extensions
{
    public static IServiceCollection AddPostgres(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IPackingListRepository, PostgresPackingListRepository>();
        services.AddScoped<IPackingListReadService, PostgresPackingListReadService>();
        
        var option = configuration.GetOptions<PostgresOption>("Postgres");
        services.AddDbContext<ReadDbContext>(x=>x.UseNpgsql(option.ConnectionString));
        services.AddDbContext<WriteDbContext>(x=>x.UseNpgsql(option.ConnectionString));

        return services;
    }
}