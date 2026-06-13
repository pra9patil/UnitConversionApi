using FluentAssertions;
using UnitConversionApi.Converters;

namespace UnitConversionApi.Tests.Converters;

public class LengthConverterTests
{
    private readonly LengthConverter _converter = new();

    [Theory]
    [InlineData(1.0, "meters", "feet", 3.28084)]
    [InlineData(1.0, "miles", "kilometers", 1.609344)]
    [InlineData(100.0, "centimeters", "meters", 1.0)]
    [InlineData(1.0, "inches", "centimeters", 2.54)]
    [InlineData(1.0, "yards", "meters", 0.9144)]
    public void Convert_ShouldProduceCorrectResult(double value, string from, string to, double expected)
    {
        var result = _converter.Convert(value, from, to);
        result.Should().BeApproximately(expected, precision: 0.00001);
    }

    [Theory]
    [InlineData("m", "meters")]
    [InlineData("ft", "feet")]
    [InlineData("km", "kilometers")]
    [InlineData("mile", "miles")]
    [InlineData("foot", "feet")]
    public void Convert_ShouldResolveAliases(string alias, string canonical)
    {
        var result = _converter.Convert(1.0, alias, canonical);
        result.Should().BeApproximately(1.0, precision: 0.000001);
    }

    [Fact]
    public void Convert_SameUnit_ShouldReturnSameValue()
    {
        _converter.Convert(42.5, "meters", "meters").Should().Be(42.5);
    }

    [Fact]
    public void CanConvert_UnknownUnit_ShouldReturnFalse()
    {
        _converter.CanConvert("meters", "parsecs").Should().BeFalse();
    }

    [Fact]
    public void Convert_UnknownUnit_ShouldThrowArgumentException()
    {
        var act = () => _converter.Convert(1.0, "meters", "parsecs");
        act.Should().Throw<ArgumentException>().WithMessage("*parsecs*");
    }
}

public class TemperatureConverterTests
{
    private readonly TemperatureConverter _converter = new();

    [Theory]
    [InlineData(0.0, "celsius", "fahrenheit", 32.0)]
    [InlineData(100.0, "celsius", "fahrenheit", 212.0)]
    [InlineData(32.0, "fahrenheit", "celsius", 0.0)]
    [InlineData(0.0, "celsius", "kelvin", 273.15)]
    [InlineData(-273.15, "celsius", "kelvin", 0.0)]
    [InlineData(300.0, "kelvin", "celsius", 26.85)]
    public void Convert_ShouldProduceCorrectResult(double value, string from, string to, double expected)
    {
        var result = _converter.Convert(value, from, to);
        result.Should().BeApproximately(expected, precision: 0.001);
    }

    [Fact]
    public void Convert_BelowAbsoluteZero_ShouldThrow()
    {
        var act = () => _converter.Convert(-300.0, "celsius", "kelvin");
        act.Should().Throw<ArgumentOutOfRangeException>().WithMessage("*absolute zero*");
    }

    [Theory]
    [InlineData("c", "celsius")]
    [InlineData("f", "fahrenheit")]
    [InlineData("k", "kelvin")]
    public void Convert_ShouldResolveAliases(string alias, string canonical)
    {
        var result = _converter.Convert(0.0, alias, canonical);
        result.Should().BeApproximately(0.0, precision: 0.001);
    }
}

public class WeightConverterTests
{
    private readonly WeightConverter _converter = new();

    [Theory]
    [InlineData(1.0, "kilograms", "pounds", 2.20462)]
    [InlineData(1.0, "pounds", "kilograms", 0.453592)]
    [InlineData(1000.0, "grams", "kilograms", 1.0)]
    [InlineData(1.0, "stone", "pounds", 14.0)]
    public void Convert_ShouldProduceCorrectResult(double value, string from, string to, double expected)
    {
        var result = _converter.Convert(value, from, to);
        result.Should().BeApproximately(expected, precision: 0.001);
    }
}

public class VolumeConverterTests
{
    private readonly VolumeConverter _converter = new();

    [Theory]
    [InlineData(1.0, "liters", "milliliters", 1000.0)]
    [InlineData(1.0, "gallons", "liters", 3.78541)]
    [InlineData(1.0, "cubic meters", "liters", 1000.0)]
    public void Convert_ShouldProduceCorrectResult(double value, string from, string to, double expected)
    {
        var result = _converter.Convert(value, from, to);
        result.Should().BeApproximately(expected, precision: 0.001);
    }
}

public class SpeedConverterTests
{
    private readonly SpeedConverter _converter = new();

    [Theory]
    [InlineData(100.0, "km/h", "mph", 62.1371)]
    [InlineData(1.0, "knots", "km/h", 1.852)]
    [InlineData(1.0, "m/s", "km/h", 3.6)]
    public void Convert_ShouldProduceCorrectResult(double value, string from, string to, double expected)
    {
        var result = _converter.Convert(value, from, to);
        result.Should().BeApproximately(expected, precision: 0.001);
    }
}
