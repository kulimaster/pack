using Microsoft.EntityFrameworkCore;
using Pack.Application.DTO;
using Pack.Application.Services;
using Pack.Infrastructure.EF.Contexts;
using Pack.Infrastructure.EF.Models;

namespace Pack.Infrastructure.EF.Services;

internal sealed class PostgresPackingListReadService : IPackingListReadService
{
    private readonly DbSet<PackingListReadModel> _packingLists;
    
    public PostgresPackingListReadService(ReadDbContext context)
    {
        _packingLists = context.PackingLists;
    }
    
    public Task<IEnumerable<PackingListDto>> SearchAsync(string searchPhrase)
    {
        throw new NotImplementedException();
    }

    public Task<bool> ExistByNameAsync(string name)
    {
        return _packingLists.AnyAsync(pl => pl.Name == name);
    }
}