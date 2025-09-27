using Pack.Shared.Abstractions.Exceptions;

namespace Pack.Domain.Exceptions;

public class EmptyPackingListException : PackException
{
    public EmptyPackingListException() 
        : base("Packing list cannot be empty. Please add at least one item to the packing list.")
    {
    }
    
}