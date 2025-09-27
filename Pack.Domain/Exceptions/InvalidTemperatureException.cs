using Pack.Shared.Abstractions.Exceptions;

namespace Pack.Domain.Exceptions;

public class InvalidTemperatureException : PackException
{
    public InvalidTemperatureException(double temperature) 
        : base($"Value {temperature} is invalid temperature")
    {
    }
}