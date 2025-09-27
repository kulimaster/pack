using Pack.Domain.ValueObjects;

namespace Pack.Domain.Policies;

public interface IPackingItemsPolicy
{
    bool IsApplicable(PolicyData data);
    IEnumerable<PackingItem> GenerateItems(PolicyData data);
}