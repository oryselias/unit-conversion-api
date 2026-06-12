using UnitConversion.Core;

namespace UnitConversion.Core.Tests;

public class ConversionServiceTests
{
    private readonly ConversionService _service = new(new InMemoryUnitRegistry());

    [Fact]
    public void Convert_MetersToFeet_ReturnsExpectedValue()
    {
        var result = _service.Convert(12, "m", "ft");
        Assert.Equal(39.3701, result, precision: 4);
    }

    [Fact]
    public void Convert_CelsiusToFahrenheit_ReturnsExpectedValue()
    {
        var result = _service.Convert(100, "C", "F");
        Assert.Equal(212, result, precision: 4);
    }

    [Fact]
    public void Convert_CelsiusToKelvin_ReturnsExpectedValue()
    {
        var result = _service.Convert(0, "C", "K");
        Assert.Equal(273.15, result, precision: 4);
    }

    [Fact]
    public void Convert_KilogramsToPounds_ReturnsExpectedValue()
    {
        var result = _service.Convert(1, "kg", "lb");
        Assert.Equal(2.20462, result, precision: 5);
    }

    [Fact]
    public void Convert_SameUnit_ReturnsIdentity()
    {
        var result = _service.Convert(42, "m", "m");
        Assert.Equal(42, result);
    }

    [Fact]
    public void Convert_RoundTrip_IsSymmetric()
    {
        const double original = 17.5;
        var converted = _service.Convert(original, "km", "mi");
        var roundTripped = _service.Convert(converted, "mi", "km");
        Assert.Equal(original, roundTripped, precision: 10);
    }

    [Theory]
    [InlineData("meter", "ft")]
    [InlineData("M", "FT")]
    [InlineData("feet", "m")]
    public void Convert_ResolvesAliasesAndCase(string from, string to)
    {
        var result = _service.Convert(1, from, to);
        Assert.True(result > 0);
    }

    [Fact]
    public void Convert_UnknownUnit_Throws()
    {
        Assert.Throws<UnknownUnitException>(() => _service.Convert(1, "xyz", "m"));
    }

    [Fact]
    public void Convert_CrossCategory_Throws()
    {
        Assert.Throws<CrossCategoryConversionException>(() => _service.Convert(1, "m", "kg"));
    }

    [Theory]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void Convert_NonFiniteInput_Throws(double value)
    {
        var ex = Assert.Throws<InvalidValueException>(() => _service.Convert(value, "m", "ft"));
        Assert.Contains("Invalid conversion value", ex.Message);
    }

    [Fact]
    public void Convert_NonFiniteResult_Throws()
    {
        var ex = Assert.Throws<InvalidValueException>(() => _service.Convert(1e308, "km", "mm"));
        Assert.Equal("Result exceeds representable range.", ex.Message);
    }
}
