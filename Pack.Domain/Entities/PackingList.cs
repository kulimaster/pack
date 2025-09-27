using Pack.Domain.Events;
using Pack.Domain.Exceptions;
using Pack.Domain.ValueObjects;
using Pack.Shared.Abstractions.Domain;

namespace Pack.Domain.Entities;

public class PackingList : AggregateRoot<PackingListId>
{
    public PackingListId Id { get; private set; }

    public PackingListName _name;
    public Localization _localization;
    
    private readonly LinkedList<PackingItem> _items = new();
    
    internal PackingList(PackingListId id, PackingListName name, Localization localization)
    {
        Id = id;
        _name = name;
        _localization = localization;
    }

    private PackingList()
    {
        
    }

    public void AddItem(PackingItem item)
    {
        var alreadyExists = _items.Any(i => i.Name == item.Name);

        if (alreadyExists)
        {
            throw new PackingItemAlreadyException(_name, item.Name);
        }
        
        _items.AddLast(item);
        AddEvent(new PackingItemAdded(this, item));
    }
    
    public void AddItems(IEnumerable<PackingItem> items)
    {
        foreach (var item in items)
        {
            AddItem(item);
        }
    }

    public void PackItem(string itemName)
    {
        var item = GetItem(itemName);
        var packedItem = item with { IsPacked = true };

        _items.Find(item).Value = packedItem;
        AddEvent(new PackingItemPacked(this, packedItem));
    }

    public void RemoveItem(string itemName)
    {
        var item = GetItem(itemName);
        _items.Remove(item);
        AddEvent(new PackingItemRemoved(this, item));
    }
    
    private PackingItem GetItem(string itemName)
    {
        return _items.SingleOrDefault(i => i.Name == itemName) 
               ?? throw new PackingItemNotFoundException(_name, itemName);
    }
}