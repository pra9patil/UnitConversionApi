namespace UnitConversionApi.Converters;

/// <summary>
/// Converts between units of volume. Base unit: liters.
/// </summary>
public sealed class VolumeConverter : LinearUnitConverter
{
    public override string Category => "Volume";

    protected override IReadOnlyDictionary<string, double> FactorsToBase { get; } =
        new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase)
        {
            ["liters"]              = 1.0,
            ["milliliters"]         = 0.001,
            ["cubic meters"]        = 1000.0,
            ["cubic centimeters"]   = 0.001,
            ["gallons"]             = 3.785411784,      // US liquid gallon
            ["quarts"]              = 0.946352946,
            ["pints"]               = 0.473176473,
            ["cups"]                = 0.2365882365,
            ["fluid ounces"]        = 0.0295735295625,
            ["tablespoons"]         = 0.01478676478125,
            ["teaspoons"]           = 0.00492892159375,
            ["imperial gallons"]    = 4.54609,
            ["cubic feet"]          = 28.316846592,
            ["cubic inches"]        = 0.016387064,
        };

    protected override IReadOnlyDictionary<string, string> AliasMap { get; } =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["l"]               = "liters",
            ["liter"]           = "liters",
            ["litre"]           = "liters",
            ["litres"]          = "liters",
            ["ml"]              = "milliliters",
            ["milliliter"]      = "milliliters",
            ["millilitre"]      = "milliliters",
            ["millilitres"]     = "milliliters",
            ["m3"]              = "cubic meters",
            ["cubic meter"]     = "cubic meters",
            ["cubic metre"]     = "cubic meters",
            ["cc"]              = "cubic centimeters",
            ["cm3"]             = "cubic centimeters",
            ["gal"]             = "gallons",
            ["gallon"]          = "gallons",
            ["us gallon"]       = "gallons",
            ["qt"]              = "quarts",
            ["quart"]           = "quarts",
            ["pt"]              = "pints",
            ["pint"]            = "pints",
            ["cup"]             = "cups",
            ["fl oz"]           = "fluid ounces",
            ["fluid ounce"]     = "fluid ounces",
            ["tbsp"]            = "tablespoons",
            ["tablespoon"]      = "tablespoons",
            ["tsp"]             = "teaspoons",
            ["teaspoon"]        = "teaspoons",
            ["imp gal"]         = "imperial gallons",
            ["imperial gallon"] = "imperial gallons",
            ["ft3"]             = "cubic feet",
            ["cubic foot"]      = "cubic feet",
            ["in3"]             = "cubic inches",
            ["cubic inch"]      = "cubic inches",
        };
}

/// <summary>
/// Converts between units of speed. Base unit: meters per second.
/// </summary>
public sealed class SpeedConverter : LinearUnitConverter
{
    public override string Category => "Speed";

    protected override IReadOnlyDictionary<string, double> FactorsToBase { get; } =
        new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase)
        {
            ["meters per second"]   = 1.0,
            ["kilometers per hour"] = 1.0 / 3.6,
            ["miles per hour"]      = 0.44704,
            ["knots"]               = 0.514444,
            ["feet per second"]     = 0.3048,
            ["mach"]                = 340.29,
        };

    protected override IReadOnlyDictionary<string, string> AliasMap { get; } =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["m/s"]     = "meters per second",
            ["mps"]     = "meters per second",
            ["km/h"]    = "kilometers per hour",
            ["kph"]     = "kilometers per hour",
            ["kmh"]     = "kilometers per hour",
            ["mph"]     = "miles per hour",
            ["mi/h"]    = "miles per hour",
            ["kn"]      = "knots",
            ["kt"]      = "knots",
            ["knot"]    = "knots",
            ["fps"]     = "feet per second",
            ["ft/s"]    = "feet per second",
            ["ma"]      = "mach",
        };
}
