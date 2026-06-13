namespace UnitConversionApi.Converters;

/// <summary>
/// Base class for unit categories where conversion can be expressed as a linear scale
/// factor relative to a common base unit (e.g., all lengths relative to meters).
///
/// To add a new linear category, create a subclass, provide the factor dictionary,
/// and register it in DI. No other code needs to change.
/// </summary>
public abstract class LinearUnitConverter : IUnitConverter
{
    /// <summary>
    /// Map from canonical unit name → factor to convert TO the base unit.
    /// E.g., for length: { "meters": 1.0, "feet": 0.3048, "inches": 0.0254 }
    /// </summary>
    protected abstract IReadOnlyDictionary<string, double> FactorsToBase { get; }

    /// <summary>
    /// Map from alias/abbreviation → canonical unit name.
    /// E.g., { "m": "meters", "ft": "feet", "foot": "feet" }
    /// </summary>
    protected abstract IReadOnlyDictionary<string, string> AliasMap { get; }

    public abstract string Category { get; }

    private IReadOnlyDictionary<string, IReadOnlyList<string>>? _supportedUnits;

    public IReadOnlyDictionary<string, IReadOnlyList<string>> SupportedUnits =>
        _supportedUnits ??= BuildSupportedUnits();

    private IReadOnlyDictionary<string, IReadOnlyList<string>> BuildSupportedUnits()
    {
        var result = new Dictionary<string, IReadOnlyList<string>>(StringComparer.OrdinalIgnoreCase);
        foreach (var canonical in FactorsToBase.Keys)
        {
            var aliases = AliasMap
                .Where(kv => kv.Value.Equals(canonical, StringComparison.OrdinalIgnoreCase))
                .Select(kv => kv.Key)
                .Prepend(canonical)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
            result[canonical] = aliases;
        }
        return result;
    }

    public bool CanConvert(string from, string to) =>
        Resolve(from) is not null && Resolve(to) is not null;

    public double Convert(double value, string from, string to)
    {
        var fromCanonical = Resolve(from)
            ?? throw new ArgumentException($"Unknown unit '{from}' for category '{Category}'.");
        var toCanonical = Resolve(to)
            ?? throw new ArgumentException($"Unknown unit '{to}' for category '{Category}'.");

        if (fromCanonical.Equals(toCanonical, StringComparison.OrdinalIgnoreCase))
            return value;

        // Convert to base, then to target
        var baseValue = value * FactorsToBase[fromCanonical];
        return baseValue / FactorsToBase[toCanonical];
    }

    private string? Resolve(string unit)
    {
        if (FactorsToBase.ContainsKey(unit)) return unit;
        return AliasMap.TryGetValue(unit, out var canonical) ? canonical : null;
    }
}
