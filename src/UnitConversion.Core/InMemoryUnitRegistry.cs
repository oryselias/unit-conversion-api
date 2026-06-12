namespace UnitConversion.Core;

public sealed class InMemoryUnitRegistry : IUnitRegistry
{
    private readonly Dictionary<string, UnitDefinition> _unitsBySymbol;
    private readonly IReadOnlyList<UnitDefinition> _allUnits;

    public InMemoryUnitRegistry()
    {
        _allUnits = CreateSeedUnits();
        _unitsBySymbol = BuildLookup(_allUnits);
    }

    public UnitDefinition GetBySymbol(string symbol)
    {
        if (string.IsNullOrWhiteSpace(symbol))
        {
            throw new UnknownUnitException(symbol ?? string.Empty);
        }

        var normalized = symbol.Trim().ToLowerInvariant();
        if (_unitsBySymbol.TryGetValue(normalized, out var unit))
        {
            return unit;
        }

        throw new UnknownUnitException(symbol);
    }

    public IReadOnlyList<UnitDefinition> GetByCategory(UnitCategory category) =>
        _allUnits.Where(u => u.Category == category).ToList();

    public IReadOnlyList<UnitCategory> GetCategories() =>
        Enum.GetValues<UnitCategory>().ToList();

    private static Dictionary<string, UnitDefinition> BuildLookup(IEnumerable<UnitDefinition> units)
    {
        var lookup = new Dictionary<string, UnitDefinition>(StringComparer.OrdinalIgnoreCase);

        foreach (var unit in units)
        {
            lookup[unit.Symbol.ToLowerInvariant()] = unit;

            foreach (var alias in unit.Aliases)
            {
                lookup[alias.ToLowerInvariant()] = unit;
            }
        }

        return lookup;
    }

    private static IReadOnlyList<UnitDefinition> CreateSeedUnits()
    {
        const double fahrenheitToKelvinOffset = -32.0 * 5.0 / 9.0 + 273.15;

        return
        [
            // Length (base: meter)
            new UnitDefinition { Symbol = "m", Name = "Meter", Aliases = ["meter", "meters"], Factor = 1, Offset = 0, Category = UnitCategory.Length },
            new UnitDefinition { Symbol = "km", Name = "Kilometer", Aliases = ["kilometer", "kilometers"], Factor = 1000, Offset = 0, Category = UnitCategory.Length },
            new UnitDefinition { Symbol = "cm", Name = "Centimeter", Aliases = ["centimeter", "centimeters"], Factor = 0.01, Offset = 0, Category = UnitCategory.Length },
            new UnitDefinition { Symbol = "mm", Name = "Millimeter", Aliases = ["millimeter", "millimeters"], Factor = 0.001, Offset = 0, Category = UnitCategory.Length },
            new UnitDefinition { Symbol = "mi", Name = "Mile", Aliases = ["mile", "miles"], Factor = 1609.344, Offset = 0, Category = UnitCategory.Length },
            new UnitDefinition { Symbol = "yd", Name = "Yard", Aliases = ["yard", "yards"], Factor = 0.9144, Offset = 0, Category = UnitCategory.Length },
            new UnitDefinition { Symbol = "ft", Name = "Foot", Aliases = ["foot", "feet"], Factor = 0.3048, Offset = 0, Category = UnitCategory.Length },
            new UnitDefinition { Symbol = "in", Name = "Inch", Aliases = ["inch", "inches"], Factor = 0.0254, Offset = 0, Category = UnitCategory.Length },

            // Weight (base: kilogram)
            new UnitDefinition { Symbol = "kg", Name = "Kilogram", Aliases = ["kilogram", "kilograms"], Factor = 1, Offset = 0, Category = UnitCategory.Weight },
            new UnitDefinition { Symbol = "g", Name = "Gram", Aliases = ["gram", "grams"], Factor = 0.001, Offset = 0, Category = UnitCategory.Weight },
            new UnitDefinition { Symbol = "mg", Name = "Milligram", Aliases = ["milligram", "milligrams"], Factor = 0.000001, Offset = 0, Category = UnitCategory.Weight },
            new UnitDefinition { Symbol = "t", Name = "Metric Ton", Aliases = ["ton", "tonne", "metric ton"], Factor = 1000, Offset = 0, Category = UnitCategory.Weight },
            new UnitDefinition { Symbol = "lb", Name = "Pound", Aliases = ["pound", "pounds"], Factor = 0.45359237, Offset = 0, Category = UnitCategory.Weight },
            new UnitDefinition { Symbol = "oz", Name = "Ounce", Aliases = ["ounce", "ounces"], Factor = 0.028349523125, Offset = 0, Category = UnitCategory.Weight },

            // Temperature (base: kelvin)
            new UnitDefinition { Symbol = "K", Name = "Kelvin", Aliases = ["kelvin"], Factor = 1, Offset = 0, Category = UnitCategory.Temperature },
            new UnitDefinition { Symbol = "C", Name = "Celsius", Aliases = ["celsius", "centigrade"], Factor = 1, Offset = 273.15, Category = UnitCategory.Temperature },
            new UnitDefinition { Symbol = "F", Name = "Fahrenheit", Aliases = ["fahrenheit"], Factor = 5.0 / 9.0, Offset = fahrenheitToKelvinOffset, Category = UnitCategory.Temperature },
        ];
    }
}
