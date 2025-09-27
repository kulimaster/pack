using Pack.Shared.Abstractions.Exceptions;

namespace Pack.Domain.Exceptions;

public class PackingItemNotFoundException : PackException
{
    public PackingItemNotFoundException(string packingListId, string packingItemId)
        : base($"Packing item with ID '{packingItemId}' not found in packing list with ID '{packingListId}'.")
    {
    }
}