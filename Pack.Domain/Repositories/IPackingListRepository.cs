using Pack.Domain.Entities;
using Pack.Domain.ValueObjects;

namespace Pack.Domain.Repositories;

public interface IPackingListRepository
{
    Task<PackingList> GetAsync(PackingListId id);
    Task AddAsync(PackingList packingList);
    Task UpdateAsync(PackingList packingList);
    Task DeleteAsync(PackingListId packingList);
}