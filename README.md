# Unit Conversion API

A RESTful ASP.NET Core Web API for converting numerical values between units of measurement across multiple categories: **Length**, **Temperature**, **Weight**, **Volume**, and **Speed**.

---

## Getting Started

### Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/9.0)

### Run Locally

```bash
# Clone the repository
git clone <your-repo-url>
cd UnitConversionApi

# Run the API
dotnet run --project src/UnitConversionApi

# The API is now available at:
# http://localhost:5000  (HTTP)
# https://localhost:5001 (HTTPS)
# Swagger UI: http://localhost:5000 (opens automatically at root)
```

### Run Tests

```bash
dotnet test
```

---

## API Endpoints

### `POST /api/convert`

Converts a value from one unit to another.

**Request body:**
```json
{
  "value": 100,
  "from": "meters",
  "to": "feet"
}
```

**Response:**
```json
{
  "inputValue": 100,
  "fromUnit": "meters",
  "outputValue": 328.084,
  "toUnit": "feet",
  "category": "Length"
}
```

Units are **case-insensitive** and accept common abbreviations and aliases (e.g., `m`, `meter`, `metre`, `meters` are all valid).

### `GET /api/units`

Returns all supported units grouped by category, including accepted aliases for each unit. Use this endpoint to discover valid unit identifiers.

---

## Supported Categories and Units

| Category    | Examples                                                             |
|-------------|----------------------------------------------------------------------|
| Length      | meters, kilometers, centimeters, millimeters, miles, yards, feet, inches, nautical miles |
| Temperature | celsius, fahrenheit, kelvin, rankine                                 |
| Weight      | kilograms, grams, milligrams, pounds, ounces, stone, metric tons     |
| Volume      | liters, milliliters, gallons, quarts, pints, cups, fluid ounces, cubic meters |
| Speed       | meters per second, km/h, mph, knots, feet per second, mach          |

Full lists of accepted aliases are returned by `GET /api/units`.

---

## Design Decisions

### Extensibility via Strategy Pattern + Dependency Injection

The core challenge stated that the system should eventually support hundreds of units and conversion types. The design addresses this with a **plugin-style architecture**:

- `IUnitConverter` is the extension point. Each category (Length, Temperature, etc.) is a separate class implementing this interface.
- New categories are added by creating a new class and registering it in `Program.cs`. No existing code needs to change — this satisfies the Open/Closed Principle.
- All converters are registered as singletons and injected into `ConversionService`, which dispatches requests to the appropriate converter.

### `LinearUnitConverter` Base Class

Most unit categories (Length, Weight, Volume, Speed) follow the same pattern: convert to a common base unit, then convert from that base to the target. The `LinearUnitConverter` base class captures this once, so concrete implementations only need to provide:

1. A dictionary of factors relative to the base unit
2. A dictionary of accepted aliases

**Temperature** is the exception — Celsius, Fahrenheit, and Rankine have different zero points, so it uses Kelvin as an intermediate and implements `IUnitConverter` directly.

### Alias Resolution

Units are matched case-insensitively and resolved through an alias map before conversion. This means `km`, `KM`, `Kilometer`, and `kilometers` all resolve to the same canonical key, without any ambiguity in the conversion logic.

### Error Handling

The API returns structured `ProblemDetails` responses (RFC 7807) for all error cases:
- Unknown units → `400 Bad Request` with a descriptive message pointing to `GET /api/units`
- Mismatched categories (e.g., meters → celsius) → `400 Bad Request`
- Values below absolute zero for temperature → `400 Bad Request`

### No Database Required

Unit definitions are hardcoded as static dictionaries in the converter classes. This is appropriate for a system where the unit definitions are stable and well-known. The architecture makes it straightforward to swap in a database-backed unit registry in the future (e.g., by replacing the static dictionaries with a repository pattern), without changing the converter logic.

---

## Project Structure

```
UnitConversionApi/
├── src/
│   └── UnitConversionApi/
│       ├── Controllers/
│       │   └── ConversionController.cs   # API endpoints
│       ├── Converters/
│       │   ├── IUnitConverter.cs          # Extension contract
│       │   ├── LinearUnitConverter.cs     # Base for linear-scale categories
│       │   ├── LengthConverter.cs
│       │   ├── WeightConverter.cs
│       │   ├── TemperatureConverter.cs
│       │   └── VolumeAndSpeedConverters.cs
│       ├── Models/
│       │   ├── ConversionRequest.cs
│       │   ├── ConversionResult.cs
│       │   └── SupportedUnitsResponse.cs
│       ├── Services/
│       │   └── ConversionService.cs       # Orchestration
│       └── Program.cs
└── tests/
    └── UnitConversionApi.Tests/
        ├── Converters/
        │   └── ConverterTests.cs          # Unit tests per converter
        └── Controllers/
            └── ConversionControllerTests.cs  # Integration tests
```
