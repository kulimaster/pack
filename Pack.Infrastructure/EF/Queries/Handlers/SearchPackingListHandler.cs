using Microsoft.EntityFrameworkCore;
using Pack.Application.DTO;
using Pack.Application.Queries;
using Pack.Infrastructure.EF.Contexts;
using Pack.Infrastructure.EF.Models;
using Pack.Infrastructure.Queries;
using Pack.Shared.Abstractions.Queries;

namespace Pack.Infrastructure.EF.Queries.Handlers;

internal class SearchPackingListHandler : IQueryHandler<SearchPackingList, IEnumerable<PackingListDto>>
{
    private readonly DbSet<PackingListReadModel> _packingLists;

    public SearchPackingListHandler(ReadDbContext context)
    {
        _packingLists = context.PackingLists;
        
    }
    public async Task<IEnumerable<PackingListDto>> HandleAsync(SearchPackingList query)
    {
        var dbQuery = _packingLists
            .Include(pl => pl.Items)
            .AsQueryable();

        if (query.SearchPrase is not null)
        {
            dbQuery = dbQuery
                .Where(pl => 
                   Microsoft.EntityFrameworkCore.EF.Functions.ILike(pl.Name, $"%{query.SearchPrase}%"));
        }

        return await dbQuery.Select(pl => pl.AsDto()).AsNoTracking().ToListAsync();
    }
}