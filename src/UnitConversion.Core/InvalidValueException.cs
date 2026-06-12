namespace UnitConversion.Core;

public class InvalidValueException : Exception
{
    public InvalidValueException(double value)
        : base($"Invalid conversion value: '{value}'.")
    {
        Value = value;
    }

    public double Value { get; }
}
