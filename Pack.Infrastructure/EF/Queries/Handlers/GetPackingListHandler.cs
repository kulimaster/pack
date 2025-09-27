using Microsoft.EntityFrameworkCore;
using Pack.Application.DTO;
using Pack.Application.Queries;
using Pack.Infrastructure.EF.Contexts;
using Pack.Infrastructure.EF.Models;
using Pack.Infrastructure.Queries;
using Pack.Shared.Abstractions.Queries;

namespace Pack.Infrastructure.EF.Queries.Handlers;

internal class GetPackingListHandler : IQueryHandler<GetPackingList, PackingListDto>
{
    private readonly DbSet<PackingListReadModel> _packingLists;

    public GetPackingListHandler(ReadDbContext context) => _packingLists = context.PackingLists;
    public Task<PackingListDto> HandleAsync(GetPackingList query)
    {
        var packingList = _packingLists
            .AsNoTracking()
            .Include(pl => pl.Items)
            .Where(pl => pl.Id == query.Id)
            .Select(pl => pl.AsDto());

        return packingList.SingleOrDefaultAsync();
    }
}