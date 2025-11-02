using Flow.Api.Application.DTOs;
using Flow.Api.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Flow.Api.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VariantsController : ControllerBase
{
    private readonly IVariantService _variantService;

    public VariantsController(IVariantService variantService)
    {
        _variantService = variantService;
    }

    /// <summary>
    /// Get paginated list of variants with optional search and filters
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<ProductVariantDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<ProductVariantDto>>> GetVariants(
        [FromQuery] string? search = null,
        [FromQuery] bool? showLowStock = null,
        [FromQuery] bool? showSoldOut = null,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        // Parse boolean query parameters explicitly from query string
        bool? parsedShowLowStock = null;
        bool? parsedShowSoldOut = null;

        if (Request.Query.ContainsKey("showLowStock"))
        {
            var value = Request.Query["showLowStock"].ToString();
            if (bool.TryParse(value, out bool parsedValue))
            {
                parsedShowLowStock = parsedValue;
            }
        }

        if (Request.Query.ContainsKey("showSoldOut"))
        {
            var value = Request.Query["showSoldOut"].ToString();
            if (bool.TryParse(value, out bool parsedValue))
            {
                parsedShowSoldOut = parsedValue;
            }
        }

        var finalShowLowStock = parsedShowLowStock ?? showLowStock;
        var finalShowSoldOut = parsedShowSoldOut ?? showSoldOut;

        var result = await _variantService.GetVariantsAsync(
            search, 
            finalShowLowStock, 
            finalShowSoldOut, 
            pageNumber, 
            pageSize);
        
        return Ok(result);
    }

    /// <summary>
    /// Get variant by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ProductVariantDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductVariantDto>> GetVariant(int id)
    {
        var variant = await _variantService.GetVariantByIdAsync(id);
        if (variant == null)
            return NotFound();

        return Ok(variant);
    }

    /// <summary>
    /// Update variant (price, stock, active status)
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ProductVariantDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductVariantDto>> UpdateVariant(int id, [FromBody] UpdateVariantRequest request)
    {
        var variant = await _variantService.UpdateVariantAsync(id, request);
        if (variant == null)
            return NotFound();

        return Ok(variant);
    }

    /// <summary>
    /// Adjust stock quantity for a variant and record stock movement
    /// </summary>
    [HttpPatch("{id}/stock")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AdjustStock(int id, [FromBody] AdjustStockRequest request)
    {
        try
        {
            await _variantService.AdjustStockAsync(id, request);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid operation",
                Detail = ex.Message,
                Status = StatusCodes.Status400BadRequest
            });
        }
    }
}

