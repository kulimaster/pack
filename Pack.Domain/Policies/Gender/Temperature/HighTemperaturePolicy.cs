using Pack.Domain.ValueObjects;

namespace Pack.Domain.Policies.Gender.Temperature;

public class HighTemperaturePolicy : IPackingItemsPolicy
{
    public bool IsApplicable(PolicyData data) => data.temperature > 25;

    public IEnumerable<PackingItem> GenerateItems(PolicyData data)
        => new List<PackingItem>
        {
            new PackingItem("Sunglasses", 1),
            new PackingItem("Hat", 1),
            new PackingItem("Cream with UV filter", 2),
        };
}