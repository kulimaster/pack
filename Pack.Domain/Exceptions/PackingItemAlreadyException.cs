using Pack.Shared.Abstractions.Exceptions;

namespace Pack.Domain.Exceptions;

public class PackingItemAlreadyException : PackException
{
    public PackingItemAlreadyException(string listName, string itemName) 
        : base($"Packing item with name '{itemName}' already exists in the packing list {listName}.")
    {
    }
    
}