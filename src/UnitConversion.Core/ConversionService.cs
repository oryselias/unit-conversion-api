namespace UnitConversion.Core;

public sealed class ConversionService
{
    private readonly IUnitRegistry _registry;

    public ConversionService(IUnitRegistry registry)
    {
        _registry = registry;
    }

    public double Convert(double value, string fromSymbol, string toSymbol)
    {
        if (double.IsNaN(value) || double.IsInfinity(value))
        {
            throw new InvalidValueException(value);
        }

        var fromUnit = _registry.GetBySymbol(fromSymbol);
        var toUnit = _registry.GetBySymbol(toSymbol);

        if (fromUnit.Category != toUnit.Category)
        {
            throw new CrossCategoryConversionException(
                fromUnit.Symbol,
                toUnit.Symbol,
                fromUnit.Category,
                toUnit.Category);
        }

        var baseValue = value * fromUnit.Factor + fromUnit.Offset;
        var result = (baseValue - toUnit.Offset) / toUnit.Factor;

        if (!double.IsFinite(result))
        {
            throw new InvalidValueException("Result exceeds representable range.");
        }

        return result;
    }
}
