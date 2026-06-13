namespace UnitConversionApi.Converters;

/// <summary>
/// Converts between units of weight/mass. Base unit: kilograms.
/// </summary>
public sealed class WeightConverter : LinearUnitConverter
{
    public override string Category => "Weight";

    protected override IReadOnlyDictionary<string, double> FactorsToBase { get; } =
        new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase)
        {
            ["kilograms"]       = 1.0,
            ["grams"]           = 0.001,
            ["milligrams"]      = 0.000001,
            ["metric tons"]     = 1000.0,
            ["pounds"]          = 0.45359237,
            ["ounces"]          = 0.028349523125,
            ["stone"]           = 6.35029318,
            ["short tons"]      = 907.18474,
            ["long tons"]       = 1016.0469088,
        };

    protected override IReadOnlyDictionary<string, string> AliasMap { get; } =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["kg"]          = "kilograms",
            ["kilogram"]    = "kilograms",
            ["kilo"]        = "kilograms",
            ["g"]           = "grams",
            ["gram"]        = "grams",
            ["mg"]          = "milligrams",
            ["milligram"]   = "milligrams",
            ["t"]           = "metric tons",
            ["tonne"]       = "metric tons",
            ["tonnes"]      = "metric tons",
            ["metric ton"]  = "metric tons",
            ["lb"]          = "pounds",
            ["lbs"]         = "pounds",
            ["pound"]       = "pounds",
            ["oz"]          = "ounces",
            ["ounce"]       = "ounces",
            ["st"]          = "stone",
            ["short ton"]   = "short tons",
            ["long ton"]    = "long tons",
        };
}
