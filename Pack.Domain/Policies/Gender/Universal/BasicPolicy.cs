using Pack.Domain.ValueObjects;

namespace Pack.Domain.Policies.Gender.Universal;

public class BasicPolicy : IPackingItemsPolicy
{
    private const ushort MaximumQuantityClothes = 7;
    
    public bool IsApplicable(PolicyData data) => true;
    public IEnumerable<PackingItem> GenerateItems(PolicyData data) =>
        new List<PackingItem>
        {
            new("Pants", Math.Min(data.days, MaximumQuantityClothes)),
            new("Socks", 1),
            new("Towel", 1),
            new("Shampoo", 1),
            new("Soap", 1),
            new("Underwear", 2),
        };
}