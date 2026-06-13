namespace UnitConversionApi.Models;

/// <summary>
/// Describes a single supported unit.
/// </summary>
public record UnitInfo
{
    public required string Name { get; init; }
    public required IReadOnlyList<string> Aliases { get; init; }
    public required string Category { get; init; }
}

/// <summary>
/// Response listing all supported units grouped by category.
/// </summary>
public record SupportedUnitsResponse
{
    public required IReadOnlyDictionary<string, IReadOnlyList<UnitInfo>> Categories { get; init; }
}
