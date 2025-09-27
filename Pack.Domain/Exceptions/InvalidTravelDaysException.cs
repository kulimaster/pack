using Pack.Shared.Abstractions.Exceptions;

namespace Pack.Domain.Exceptions;

public class InvalidTravelDaysException : PackException
{
    public InvalidTravelDaysException(ushort days) : base($"Value {days} is invalid travels days")
    {
    }
}