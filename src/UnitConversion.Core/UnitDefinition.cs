namespace UnitConversion.Core;

public sealed class UnitDefinition
{
    public required string Symbol { get; init; }
    public required string Name { get; init; }
    public required IReadOnlyList<string> Aliases { get; init; }
    public required double Factor { get; init; }
    public required double Offset { get; init; }
    public required UnitCategory Category { get; init; }
}
