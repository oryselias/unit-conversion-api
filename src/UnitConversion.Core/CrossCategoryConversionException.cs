namespace UnitConversion.Core;

public class CrossCategoryConversionException : Exception
{
    public CrossCategoryConversionException(string fromSymbol, string toSymbol, UnitCategory fromCategory, UnitCategory toCategory)
        : base($"Cannot convert from '{fromSymbol}' ({fromCategory}) to '{toSymbol}' ({toCategory}).")
    {
        FromSymbol = fromSymbol;
        ToSymbol = toSymbol;
        FromCategory = fromCategory;
        ToCategory = toCategory;
    }

    public string FromSymbol { get; }
    public string ToSymbol { get; }
    public UnitCategory FromCategory { get; }
    public UnitCategory ToCategory { get; }
}
