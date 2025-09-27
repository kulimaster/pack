namespace Pack.Shared.Abstractions.Exceptions;

public abstract class PackException : Exception
{
    protected PackException(string message): base(message)
    {
    }
    
}