using Pack.Shared.Abstractions.Exceptions;

namespace Pack.Domain.Exceptions;

public class EmptyPackingListItemNameException : PackException
{
    public EmptyPackingListItemNameException() : base("Packing list item name cannot be empty.")
    {
    }
}