using Microsoft.EntityFrameworkCore;
using Pack.Domain.Entities;
using Pack.Domain.Repositories;
using Pack.Domain.ValueObjects;
using Pack.Infrastructure.EF.Contexts;

namespace Pack.Infrastructure.EF.Repositories;

internal sealed class PostgresPackingListRepository : IPackingListRepository
{
    private readonly DbSet<PackingList> _packingLists;
    private readonly WriteDbContext _writeDbContext;

    public PostgresPackingListRepository(WriteDbContext context)
    {
        _packingLists = context.PackingLists;
        _writeDbContext = context;
    }

    public Task<PackingList> GetAsync(PackingListId id) 
        => _packingLists.Include("_items").SingleOrDefaultAsync(pl => pl.Id == id);

    public  async Task AddAsync(PackingList packingList)
    {
        await _packingLists.AddAsync(packingList);
        await _writeDbContext.SaveChangesAsync();
    }

    public async Task UpdateAsync(PackingList packingList)
    {
        _packingLists.Update(packingList);
        await _writeDbContext.SaveChangesAsync();
        
    }

    public async Task DeleteAsync(PackingListId packingList)
    {
        var entity = await _packingLists.FindAsync(packingList);
        if (entity is null)
        {
            return;
        }

        _packingLists.Remove(entity);
        await _writeDbContext.SaveChangesAsync();
    }
}