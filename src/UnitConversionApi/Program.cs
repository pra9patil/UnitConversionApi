using System.Reflection;
using UnitConversionApi.Converters;
using UnitConversionApi.Services;

var builder = WebApplication.CreateBuilder(args);

// --- Services ---

builder.Services.AddControllers();

// Register all unit converters. To add a new category, simply create a class that
// implements IUnitConverter (or extends LinearUnitConverter) and add it here.
builder.Services.AddSingleton<IUnitConverter, LengthConverter>();
builder.Services.AddSingleton<IUnitConverter, WeightConverter>();
builder.Services.AddSingleton<IUnitConverter, TemperatureConverter>();
builder.Services.AddSingleton<IUnitConverter, VolumeConverter>();
builder.Services.AddSingleton<IUnitConverter, SpeedConverter>();

builder.Services.AddSingleton<ConversionService>();

// Swagger / OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title       = "Unit Conversion API",
        Version     = "v1",
        Description = "A RESTful API for converting values between units of measurement across " +
                      "multiple categories: Length, Temperature, Weight, Volume, and Speed.",
    });

    // Include XML doc comments in Swagger UI
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
        options.IncludeXmlComments(xmlPath);
});

// --- Pipeline ---

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "Unit Conversion API v1");
    options.RoutePrefix = string.Empty; // Serve Swagger UI at root
});

app.UseHttpsRedirection();
app.MapControllers();

app.Run();

// Needed for integration test project to access Program
public partial class Program { }
