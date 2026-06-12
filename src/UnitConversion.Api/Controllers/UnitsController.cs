using Microsoft.AspNetCore.Mvc;
using UnitConversion.Api.Models;
using UnitConversion.Core;

namespace UnitConversion.Api.Controllers;

[ApiController]
[Route("api/v1")]
public class UnitsController : ControllerBase
{
    private readonly IUnitRegistry _registry;

    public UnitsController(IUnitRegistry registry)
    {
        _registry = registry;
    }

    [HttpGet("categories")]
    [ProducesResponseType(typeof(IReadOnlyList<CategoryDto>), StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<CategoryDto>> GetCategories()
    {
        var categories = _registry.GetCategories()
            .Select(c => new CategoryDto(c.ToString().ToLowerInvariant()))
            .ToList();

        return Ok(categories);
    }

    [HttpGet("units")]
    [ProducesResponseType(typeof(IReadOnlyList<UnitDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public ActionResult<IReadOnlyList<UnitDto>> GetUnits([FromQuery] string? category)
    {
        if (string.IsNullOrWhiteSpace(category))
        {
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Invalid request",
                Detail = "The 'category' query parameter is required."
            });
        }

        if (!Enum.TryParse<UnitCategory>(category, ignoreCase: true, out var parsedCategory))
        {
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Invalid request",
                Detail = $"Unknown category: '{category}'."
            });
        }

        var units = _registry.GetByCategory(parsedCategory)
            .Select(u => new UnitDto(
                u.Symbol,
                u.Name,
                u.Aliases,
                u.Category.ToString().ToLowerInvariant()))
            .ToList();

        return Ok(units);
    }
}
