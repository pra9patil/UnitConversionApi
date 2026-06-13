using Microsoft.AspNetCore.Mvc;
using UnitConversionApi.Models;
using UnitConversionApi.Services;

namespace UnitConversionApi.Controllers;

/// <summary>
/// Provides endpoints for unit conversion and discovery.
/// </summary>
[ApiController]
[Route("api")]
[Produces("application/json")]
public sealed class ConversionController : ControllerBase
{
    private readonly ConversionService _conversionService;

    public ConversionController(ConversionService conversionService)
    {
        _conversionService = conversionService;
    }

    /// <summary>
    /// Converts a numeric value from one unit to another.
    /// </summary>
    /// <param name="request">The conversion request containing value, from, and to units.</param>
    /// <returns>The conversion result including the output value and category.</returns>
    /// <response code="200">Conversion successful.</response>
    /// <response code="400">Invalid input — unknown units, mismatched categories, or bad value.</response>
    [HttpPost("convert")]
    [ProducesResponseType(typeof(ConversionResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public ActionResult<ConversionResult> Convert([FromBody] ConversionRequest request)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        try
        {
            var result = _conversionService.Convert(request);
            return Ok(result);
        }
       catch (ArgumentOutOfRangeException ex)
        {
            return Problem(
                detail: ex.Message,
                statusCode: StatusCodes.Status400BadRequest,
                title: "Invalid Value");
        }
        catch (ArgumentException ex)
        {
            return Problem(
                detail: ex.Message,
                statusCode: StatusCodes.Status400BadRequest,
                title: "Conversion Error");
        }
    }

    /// <summary>
    /// Returns all supported units grouped by category.
    /// Use this to discover valid unit names and their accepted aliases.
    /// </summary>
    /// <response code="200">List of supported unit categories and their units.</response>
    [HttpGet("units")]
    [ProducesResponseType(typeof(SupportedUnitsResponse), StatusCodes.Status200OK)]
    public ActionResult<SupportedUnitsResponse> GetSupportedUnits()
    {
        return Ok(_conversionService.GetSupportedUnits());
    }
}
