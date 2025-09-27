using Pack.Domain.ValueObjects;

namespace Pack.Domain.Policies.Gender.Temperature;

internal class LighTemperaturePolicy : IPackingItemsPolicy
{
    public bool IsApplicable(PolicyData data) => data.temperature < 10;

    public IEnumerable<PackingItem> GenerateItems(PolicyData data)
        => new List<PackingItem>
        {
            new PackingItem("Winter Hat", 1),
            new PackingItem("Scarf", 1),
            new PackingItem("Gloves", 1),
            new PackingItem("Light Jacket", 1),
            new PackingItem("Warm jacket", 3),
        };
}