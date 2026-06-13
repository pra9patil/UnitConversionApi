namespace UnitConversionApi.Converters;

/// <summary>
/// Converts between units of temperature.
/// Temperature cannot use simple linear scaling because the scales have different
/// zero points, so we implement <see cref="IUnitConverter"/> directly and convert
/// via Kelvin as an intermediate (absolute zero is the universal base).
/// </summary>
public sealed class TemperatureConverter : IUnitConverter
{
    public string Category => "Temperature";

    // Each entry: canonical name → (toKelvin, fromKelvin)
    private static readonly IReadOnlyDictionary<string, (Func<double, double> ToKelvin, Func<double, double> FromKelvin)> Units =
        new Dictionary<string, (Func<double, double>, Func<double, double>)>(StringComparer.OrdinalIgnoreCase)
        {
            ["celsius"]    = (v => v + 273.15,          k => k - 273.15),
            ["fahrenheit"] = (v => (v + 459.67) * 5/9,  k => k * 9/5 - 459.67),
            ["kelvin"]     = (v => v,                    k => k),
            ["rankine"]    = (v => v * 5 / 9,            k => k * 9 / 5),
        };

    private static readonly IReadOnlyDictionary<string, string> AliasMap =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["c"]  = "celsius",
            ["°c"] = "celsius",
            ["f"]  = "fahrenheit",
            ["°f"] = "fahrenheit",
            ["k"]  = "kelvin",
            ["°k"] = "kelvin",
            ["r"]  = "rankine",
            ["°r"] = "rankine",
        };

    public IReadOnlyDictionary<string, IReadOnlyList<string>> SupportedUnits =>
        Units.ToDictionary(
            kv => kv.Key,
            kv => (IReadOnlyList<string>)AliasMap
                .Where(a => a.Value.Equals(kv.Key, StringComparison.OrdinalIgnoreCase))
                .Select(a => a.Key)
                .Prepend(kv.Key)
                .ToList(),
            StringComparer.OrdinalIgnoreCase);

    public bool CanConvert(string from, string to) =>
        Resolve(from) is not null && Resolve(to) is not null;

    public double Convert(double value, string from, string to)
    {
        var fromKey = Resolve(from)
            ?? throw new ArgumentException($"Unknown temperature unit '{from}'.");
        var toKey = Resolve(to)
            ?? throw new ArgumentException($"Unknown temperature unit '{to}'.");

        if (fromKey.Equals(toKey, StringComparison.OrdinalIgnoreCase))
            return value;

        var kelvin = Units[fromKey].ToKelvin(value);

        if (kelvin < 0)
            throw new ArgumentOutOfRangeException(nameof(value),
                "Converted value falls below absolute zero (0 K). Please check your input.");

        return Units[toKey].FromKelvin(kelvin);
    }

    private static string? Resolve(string unit)
    {
        if (Units.ContainsKey(unit)) return unit;
        return AliasMap.TryGetValue(unit, out var canonical) ? canonical : null;
    }
}
