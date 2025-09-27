using Pack.Domain.ValueObjects;

namespace Pack.Domain.Policies.Gender;

internal class FemaleGenderPolicy : IPackingItemsPolicy
{
    public bool IsApplicable(PolicyData data) => data.gender is Const.Gender.Male;

    public IEnumerable<PackingItem> GenerateItems(PolicyData data)
        => new List<PackingItem>
        {
            new PackingItem("Liptick", 1),
            new PackingItem("Powder", 10),
            new PackingItem("Eyeliner", 1),
        };
}