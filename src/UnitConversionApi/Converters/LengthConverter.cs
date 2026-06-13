namespace UnitConversionApi.Converters;

/// <summary>
/// Converts between units of length. Base unit: meters.
/// </summary>
public sealed class LengthConverter : LinearUnitConverter
{
    public override string Category => "Length";

    protected override IReadOnlyDictionary<string, double> FactorsToBase { get; } =
        new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase)
        {
            ["meters"]      = 1.0,
            ["kilometers"]  = 1000.0,
            ["centimeters"] = 0.01,
            ["millimeters"] = 0.001,
            ["miles"]       = 1609.344,
            ["yards"]       = 0.9144,
            ["feet"]        = 0.3048,
            ["inches"]      = 0.0254,
            ["nautical miles"] = 1852.0,
        };

    protected override IReadOnlyDictionary<string, string> AliasMap { get; } =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["m"]   = "meters",
            ["meter"] = "meters",
            ["metre"] = "meters",
            ["metres"] = "meters",
            ["km"]  = "kilometers",
            ["kilometre"] = "kilometers",
            ["kilometres"] = "kilometers",
            ["cm"]  = "centimeters",
            ["centimetre"] = "centimeters",
            ["centimetres"] = "centimeters",
            ["mm"]  = "millimeters",
            ["millimetre"] = "millimeters",
            ["millimetres"] = "millimeters",
            ["mi"]  = "miles",
            ["mile"] = "miles",
            ["yd"]  = "yards",
            ["yard"] = "yards",
            ["ft"]  = "feet",
            ["foot"] = "feet",
            ["in"]  = "inches",
            ["inch"] = "inches",
            ["nmi"] = "nautical miles",
            ["nm"]  = "nautical miles",
            ["nautical mile"] = "nautical miles",
        };
}
