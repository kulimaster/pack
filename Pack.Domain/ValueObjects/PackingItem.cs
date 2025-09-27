using Pack.Domain.Exceptions;

namespace Pack.Domain.ValueObjects;

public record PackingItem
{
    public string Name { get; init; }
    public int Quantity { get; init; }
    public bool IsPacked { get; init; }
    
    public PackingItem(string name, int quantity, bool isPacked = false)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new EmptyPackingListItemNameException();
        }
        Name = name;
        Quantity = quantity;
        IsPacked = isPacked;
    }
}