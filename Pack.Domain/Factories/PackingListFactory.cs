using Pack.Domain.Const;
using Pack.Domain.Entities;
using Pack.Domain.Policies;
using Pack.Domain.ValueObjects;

namespace Pack.Domain.Factories;

public sealed class PackingListFactory(IEnumerable<IPackingItemsPolicy> packingItemsPolicies) : IPackingListFactory
{
    public PackingList Create(PackingListId id, PackingListName name, Localization localization) =>
        new PackingList(id, name, localization);

    public PackingList CreateWithDefaultItems(PackingListId id, PackingListName name, TravelDays days, Gender gender,
        Temperature temperature, Localization localization)
    {
        var data = new PolicyData(days, gender, temperature, localization);
        var applicablePolicies = packingItemsPolicies.Where(x => x.IsApplicable(data));
        var items = applicablePolicies
            .SelectMany(policy => policy.GenerateItems(data));
        
        var packingList = Create(id, name, localization);
        
        packingList.AddItems(items);
        return packingList;
    }
}