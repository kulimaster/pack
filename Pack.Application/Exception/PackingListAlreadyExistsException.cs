using Pack.Shared.Abstractions.Exceptions;

namespace Pack.Application.Exception;

public class PackingListAlreadyExistsException : PackException
{
    public PackingListAlreadyExistsException(string name) 
        : base($"Packing list with bane: {name} already exists.")
    {
    }
    
}