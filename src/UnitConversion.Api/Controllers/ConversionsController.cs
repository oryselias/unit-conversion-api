using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using UnitConversion.Api.Models;
using UnitConversion.Core;

namespace UnitConversion.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class ConversionsController : ControllerBase
{
    private readonly ConversionService _conversionService;
    private readonly IUnitRegistry _registry;

    public ConversionsController(ConversionService conversionService, IUnitRegistry registry)
    {
        _conversionService = conversionService;
        _registry = registry;
    }

    [HttpGet]
    [ProducesResponseType(typeof(ConversionResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public ActionResult<ConversionResponseDto> Convert(
        [FromQuery] string from,
        [FromQuery] string to,
        [FromQuery] string? value)
    {
        if (string.IsNullOrWhiteSpace(from) || string.IsNullOrWhiteSpace(to))
        {
            return BadRequest(CreateProblem("Both 'from' and 'to' unit symbols are required."));
        }

        if (string.IsNullOrWhiteSpace(value)
            || !double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var numericValue))
        {
            return BadRequest(CreateProblem("A valid numeric 'value' query parameter is required."));
        }

        try
        {
            var fromUnit = _registry.GetBySymbol(from);
            var result = _conversionService.Convert(numericValue, from, to);

            return Ok(new ConversionResponseDto(
                numericValue,
                fromUnit.Symbol,
                _registry.GetBySymbol(to).Symbol,
                result,
                fromUnit.Category.ToString().ToLowerInvariant()));
        }
        catch (UnknownUnitException ex)
        {
            return BadRequest(CreateProblem(ex.Message));
        }
        catch (CrossCategoryConversionException ex)
        {
            return BadRequest(CreateProblem(ex.Message));
        }
        catch (InvalidValueException ex)
        {
            return BadRequest(CreateProblem(ex.Message));
        }
    }

    private ProblemDetails CreateProblem(string detail) =>
        new()
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "Conversion request failed",
            Detail = detail
        };
}
