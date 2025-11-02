using Flow.Api.Application.DTOs;
using Flow.Api.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Flow.Api.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BundlesController : ControllerBase
{
    private readonly IBundleService _bundleService;
    private readonly ILogger<BundlesController> _logger;

    public BundlesController(IBundleService bundleService, ILogger<BundlesController> logger)
    {
        _bundleService = bundleService;
        _logger = logger;
    }

    /// <summary>
    /// Get paginated list of bundles with optional search
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<BundleDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<BundleDto>>> GetBundles(
        [FromQuery] string? search = null,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        var result = await _bundleService.GetBundlesAsync(search, pageNumber, pageSize);
        return Ok(result);
    }

    /// <summary>
    /// Get bundle by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(BundleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BundleDto>> GetBundle(int id)
    {
        var bundle = await _bundleService.GetBundleByIdAsync(id);
        if (bundle == null)
            return NotFound();

        return Ok(bundle);
    }

    /// <summary>
    /// Create a new bundle with items (MASTER or VARIANT type)
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(BundleDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<BundleDto>> CreateBundle([FromBody] CreateBundleRequest request)
    {
        try
        {
            var bundle = await _bundleService.CreateBundleAsync(request);
            return CreatedAtAction(nameof(GetBundle), new { id = bundle.Id }, bundle);
        }
        catch (Exception ex)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Invalid operation",
                Detail = ex.Message,
                Status = StatusCodes.Status400BadRequest
            });
        }
    }

    /// <summary>
    /// Update bundle information and items
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(BundleDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BundleDto>> UpdateBundle(int id, [FromBody] UpdateBundleRequest request)
    {
        var bundle = await _bundleService.UpdateBundleAsync(id, request);
        if (bundle == null)
            return NotFound();

        return Ok(bundle);
    }

    /// <summary>
    /// Soft delete bundle (sets Active = false)
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteBundle(int id)
    {
        var deleted = await _bundleService.DeleteBundleAsync(id);
        if (!deleted)
            return NotFound();

        return NoContent();
    }

    /// <summary>
    /// Get computed bundle stock
    /// Algorithm: MIN( floor(stock_i / qty_i) for all items )
    /// For MASTER items: sum all active variants' stocks
    /// </summary>
    [HttpGet("{id}/stock")]
    [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<int>> GetBundleStock(
        int id,
        [FromQuery] int? warehouseId = null)
    {
        try
        {
            var stock = await _bundleService.GetBundleStockAsync(id, warehouseId);
            return Ok(new { stock });
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new ProblemDetails
            {
                Title = "Bundle not found",
                Detail = ex.Message,
                Status = StatusCodes.Status404NotFound
            });
        }
    }

    /// <summary>
    /// Reserve bundle quantity with transaction
    /// Locks variants, validates stock, decrements quantities, and records stock movements
    /// </summary>
    [HttpPost("{id}/reserve")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ReserveBundle(int id, [FromBody] ReserveBundleRequest request)
    {
        try
        {
            await _bundleService.ReserveBundleAsync(id, request);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new ProblemDetails
            {
                Title = "Reservation failed",
                Detail = ex.Message,
                Status = StatusCodes.Status409Conflict
            });
        }
    }
}

