using Pack.Domain.Exceptions;

namespace Pack.Domain.ValueObjects;

public record Temperature
{
    public double Value { get; }

    public Temperature(double value)
    {
        if (value is -100 or > 100)
        {
            throw new InvalidTemperatureException(value);
        }
        
        Value = value;
    }
    
    public static implicit operator double(Temperature days) => days.Value;
    public static implicit operator Temperature(double days) => new(days);
}