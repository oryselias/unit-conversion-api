namespace UnitConversion.Core;

public class UnknownUnitException : Exception
{
    public UnknownUnitException(string symbol)
        : base($"Unknown unit symbol: '{symbol}'.")
    {
        Symbol = symbol;
    }

    public string Symbol { get; }
}
