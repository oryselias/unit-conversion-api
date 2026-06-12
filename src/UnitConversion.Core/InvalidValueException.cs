namespace UnitConversion.Core;

public class InvalidValueException : Exception
{
    public InvalidValueException(double value)
        : base($"Invalid conversion value: '{value}'.")
    {
        Value = value;
    }

    public InvalidValueException(string message)
        : base(message)
    {
    }

    public double Value { get; }
}
