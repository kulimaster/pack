using Pack.Shared.Abstractions.Exceptions;

namespace Pack.Domain.Exceptions;

public class EmptyPackingListNameException : PackException
{
    public EmptyPackingListNameException() : base("Packing list name cannot be empty.")
    {
    }
}