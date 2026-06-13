using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using UnitConversionApi.Models;

namespace UnitConversionApi.Tests.Controllers;

public class ConversionControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ConversionControllerTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task PostConvert_ValidRequest_Returns200WithResult()
    {
        var request = new ConversionRequest
        {
            Value = 100.0,
            From  = "meters",
            To    = "feet",
        };

        var response = await _client.PostAsJsonAsync("/api/convert", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var result = await response.Content.ReadFromJsonAsync<ConversionResult>();
        result.Should().NotBeNull();
        result!.OutputValue.Should().BeApproximately(328.084, precision: 0.001);
        result.Category.Should().Be("Length");
    }

    [Fact]
    public async Task PostConvert_TemperatureConversion_Returns200WithResult()
    {
        var request = new ConversionRequest { Value = 0.0, From = "celsius", To = "fahrenheit" };

        var response = await _client.PostAsJsonAsync("/api/convert", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<ConversionResult>();
        result!.OutputValue.Should().BeApproximately(32.0, precision: 0.001);
    }

    [Fact]
    public async Task PostConvert_UnknownUnit_Returns400()
    {
        var request = new ConversionRequest { Value = 1.0, From = "meters", To = "parsecs" };

        var response = await _client.PostAsJsonAsync("/api/convert", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PostConvert_MismatchedCategories_Returns400()
    {
        var request = new ConversionRequest { Value = 1.0, From = "meters", To = "celsius" };

        var response = await _client.PostAsJsonAsync("/api/convert", request);

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PostConvert_WithAlias_Returns200()
    {
        var request = new ConversionRequest { Value = 1.0, From = "km", To = "m" };

        var response = await _client.PostAsJsonAsync("/api/convert", request);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<ConversionResult>();
        result!.OutputValue.Should().BeApproximately(1000.0, precision: 0.001);
    }

    [Fact]
    public async Task GetUnits_Returns200WithCategories()
    {
        var response = await _client.GetAsync("/api/units");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var result = await response.Content.ReadFromJsonAsync<SupportedUnitsResponse>();
        result.Should().NotBeNull();
        result!.Categories.Should().ContainKey("Length");
        result.Categories.Should().ContainKey("Temperature");
        result.Categories.Should().ContainKey("Weight");
        result.Categories.Should().ContainKey("Volume");
        result.Categories.Should().ContainKey("Speed");
    }
}
