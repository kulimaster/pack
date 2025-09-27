using Pack.Domain.ValueObjects;

namespace Pack.Domain.Policies.Gender;

internal class MaleGenderPolicy : IPackingItemsPolicy
{
    public bool IsApplicable(PolicyData data) => data.gender is Const.Gender.Male;

    public IEnumerable<PackingItem> GenerateItems(PolicyData data)
        => new List<PackingItem>
        {
            new("Laptop", 1),
            new("Beer", 10),
            new("Book", 1),
        };
}