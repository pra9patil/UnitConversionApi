namespace UnitConversionApi.Converters;

/// <summary>
/// Defines a converter for a specific category of units (e.g., Length, Temperature).
/// Each converter is responsible for one category, making the system easy to extend
/// by registering new implementations via dependency injection.
/// </summary>
public interface IUnitConverter
{
    /// <summary>The category name this converter handles (e.g., "Length").</summary>
    string Category { get; }

    /// <summary>
    /// Returns all canonical unit names and their aliases that this converter supports.
    /// Key = canonical name, Value = list of accepted aliases (including the canonical name itself).
    /// </summary>
    IReadOnlyDictionary<string, IReadOnlyList<string>> SupportedUnits { get; }

    /// <summary>
    /// Returns true if this converter can handle the given unit identifier.
    /// </summary>
    bool CanConvert(string from, string to);

    /// <summary>
    /// Converts <paramref name="value"/> from <paramref name="from"/> to <paramref name="to"/>.
    /// Throws <see cref="ArgumentException"/> if the units are unsupported.
    /// </summary>
    double Convert(double value, string from, string to);
}
