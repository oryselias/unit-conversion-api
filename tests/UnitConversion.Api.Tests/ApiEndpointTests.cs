using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace UnitConversion.Api.Tests;

public class ConversionsEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ConversionsEndpointTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Convert_ValidRequest_Returns200WithResult()
    {
        var response = await _client.GetAsync("/api/v1/conversions?from=m&to=ft&value=12");

        response.EnsureSuccessStatusCode();
        var payload = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(12, payload.GetProperty("inputValue").GetDouble());
        Assert.Equal("m", payload.GetProperty("fromUnit").GetString());
        Assert.Equal("ft", payload.GetProperty("toUnit").GetString());
        Assert.Equal(39.3701, payload.GetProperty("result").GetDouble(), precision: 4);
    }

    [Fact]
    public async Task Convert_UnknownUnit_Returns400ProblemDetails()
    {
        var response = await _client.GetAsync("/api/v1/conversions?from=xyz&to=m&value=1");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Conversion request failed", problem.GetProperty("title").GetString());
    }

    [Fact]
    public async Task Convert_CrossCategory_Returns400ProblemDetails()
    {
        var response = await _client.GetAsync("/api/v1/conversions?from=m&to=kg&value=1");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Contains("Cannot convert", problem.GetProperty("detail").GetString());
    }

    [Theory]
    [InlineData("/api/v1/conversions?from=m&to=ft")]
    [InlineData("/api/v1/conversions?from=m&to=ft&value=abc")]
    public async Task Convert_InvalidValue_Returns400(string url)
    {
        var response = await _client.GetAsync(url);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Convert_CommaSeparatedValue_Returns400()
    {
        var response = await _client.GetAsync("/api/v1/conversions?from=m&to=ft&value=1%2C234");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Conversion request failed", problem.GetProperty("title").GetString());
    }

    [Fact]
    public async Task Convert_OverflowingResult_Returns400()
    {
        var response = await _client.GetAsync("/api/v1/conversions?from=km&to=mm&value=1e308");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var problem = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Contains("representable range", problem.GetProperty("detail").GetString());
    }

    [Theory]
    [InlineData("NaN")]
    [InlineData("Infinity")]
    public async Task Convert_NonFiniteValue_Returns400(string value)
    {
        var response = await _client.GetAsync($"/api/v1/conversions?from=m&to=ft&value={value}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}

public class UnitsEndpointTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public UnitsEndpointTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetCategories_ReturnsSeededCategories()
    {
        var response = await _client.GetAsync("/api/v1/categories");
        response.EnsureSuccessStatusCode();

        var categories = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(3, categories.GetArrayLength());
    }

    [Fact]
    public async Task GetUnits_ForLength_ReturnsSeededUnits()
    {
        var response = await _client.GetAsync("/api/v1/units?category=length");
        response.EnsureSuccessStatusCode();

        var units = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(8, units.GetArrayLength());
    }
}
