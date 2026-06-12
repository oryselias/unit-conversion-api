namespace UnitConversion.Core;

public interface IUnitRegistry
{
    UnitDefinition GetBySymbol(string symbol);
    IReadOnlyList<UnitDefinition> GetByCategory(UnitCategory category);
    IReadOnlyList<UnitCategory> GetCategories();
}
