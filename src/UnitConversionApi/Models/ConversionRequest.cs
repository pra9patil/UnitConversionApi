namespace UnitConversionApi.Models;

/// <summary>
/// Represents a request to convert a value from one unit to another.
/// </summary>
public record ConversionRequest
{
    /// <summary>The numeric value to convert.</summary>
    public required double Value { get; init; }

    /// <summary>The unit to convert from (e.g., "meters", "celsius", "kg").</summary>
    public required string From { get; init; }

    /// <summary>The unit to convert to (e.g., "feet", "fahrenheit", "lb").</summary>
    public required string To { get; init; }
}
