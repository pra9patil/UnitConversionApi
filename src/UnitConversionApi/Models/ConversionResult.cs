namespace UnitConversionApi.Models;

/// <summary>
/// Represents the result of a unit conversion.
/// </summary>
public record ConversionResult
{
    /// <summary>The original input value.</summary>
    public required double InputValue { get; init; }

    /// <summary>The unit converted from.</summary>
    public required string FromUnit { get; init; }

    /// <summary>The converted output value.</summary>
    public required double OutputValue { get; init; }

    /// <summary>The unit converted to.</summary>
    public required string ToUnit { get; init; }

    /// <summary>The category of conversion (e.g., "Length", "Temperature").</summary>
    public required string Category { get; init; }
}
