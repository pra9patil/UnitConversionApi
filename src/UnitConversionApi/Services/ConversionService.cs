using UnitConversionApi.Converters;
using UnitConversionApi.Models;

namespace UnitConversionApi.Services;

/// <summary>
/// Orchestrates unit conversion by delegating to the appropriate <see cref="IUnitConverter"/>
/// based on the requested units. New categories are supported simply by registering a new
/// <see cref="IUnitConverter"/> implementation in the DI container.
/// </summary>
public sealed class ConversionService
{
    private readonly IReadOnlyList<IUnitConverter> _converters;

    public ConversionService(IEnumerable<IUnitConverter> converters)
    {
        _converters = converters.ToList();
    }

    /// <summary>
    /// Converts a value from one unit to another.
    /// </summary>
    /// <exception cref="ArgumentException">
    /// Thrown when no converter supports the requested unit combination,
    /// or the units belong to different categories.
    /// </exception>
    public ConversionResult Convert(ConversionRequest request)
    {
        var from = request.From.Trim().ToLowerInvariant();
        var to = request.To.Trim().ToLowerInvariant();

        var converter = _converters.FirstOrDefault(c => c.CanConvert(from, to))
            ?? throw new ArgumentException(
                $"No converter found for '{request.From}' → '{request.To}'. " +
                $"Units may be unknown or belong to different categories. " +
                $"Call GET /api/units for a list of supported units.");

        var result = converter.Convert(request.Value, from, to);

        return new ConversionResult
        {
            InputValue  = request.Value,
            FromUnit    = request.From,
            OutputValue = Math.Round(result, 10),
            ToUnit      = request.To,
            Category    = converter.Category,
        };
    }

    /// <summary>
    /// Returns all supported units grouped by category.
    /// </summary>
    public SupportedUnitsResponse GetSupportedUnits()
    {
        var categories = _converters.ToDictionary(
            c => c.Category,
            c => (IReadOnlyList<UnitInfo>)c.SupportedUnits
                .Select(kv => new UnitInfo
                {
                    Name     = kv.Key,
                    Aliases  = kv.Value,
                    Category = c.Category,
                })
                .OrderBy(u => u.Name)
                .ToList(),
            StringComparer.OrdinalIgnoreCase);

        return new SupportedUnitsResponse { Categories = categories };
    }
}
