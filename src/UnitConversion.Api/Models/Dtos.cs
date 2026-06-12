namespace UnitConversion.Api.Models;

public sealed record ConversionResponseDto(
    double InputValue,
    string FromUnit,
    string ToUnit,
    double Result,
    string Category);

public sealed record CategoryDto(string Name);

public sealed record UnitDto(
    string Symbol,
    string Name,
    IReadOnlyList<string> Aliases,
    string Category);
