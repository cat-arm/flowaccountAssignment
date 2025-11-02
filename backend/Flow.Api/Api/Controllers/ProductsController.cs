using Flow.Api.Application.DTOs;
using Flow.Api.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Flow.Api.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    /// <summary>
    /// Get paginated list of products with optional search and filters
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<ProductDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<ProductDto>>> GetProducts(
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

        var result = await _productService.GetProductsAsync(search, finalShowLowStock, finalShowSoldOut, pageNumber, pageSize);
        
        return Ok(result);
    }

    /// <summary>
    /// Get product by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductDto>> GetProduct(int id)
    {
        var product = await _productService.GetProductByIdAsync(id);
        if (product == null)
            return NotFound();

        return Ok(product);
    }

    /// <summary>
    /// Create a new product with optional variant options and variants
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ProductDto>> CreateProduct([FromBody] CreateProductRequest request)
    {
        try
        {
            var product = await _productService.CreateProductAsync(request);
            return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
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

    /// <summary>
    /// Update product basic information and optionally upsert variant options
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductDto>> UpdateProduct(int id, [FromBody] UpdateProductRequest request)
    {
        var product = await _productService.UpdateProductAsync(id, request);
        if (product == null)
            return NotFound();

        return Ok(product);
    }

    /// <summary>
    /// Soft delete product (sets Active = false)
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        var deleted = await _productService.DeleteProductAsync(id);
        if (!deleted)
            return NotFound();

        return NoContent();
    }

    /// <summary>
    /// Bulk create variants for a product in a transaction
    /// </summary>
    [HttpPost("{id}/variants:bulk")]
    [ProducesResponseType(typeof(List<ProductVariantDto>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<List<ProductVariantDto>>> BulkCreateVariants(
        int id,
        [FromBody] BulkCreateVariantsRequest request)
    {
        try
        {
            var variants = await _productService.BulkCreateVariantsAsync(id, request);
            return CreatedAtAction(nameof(GetProduct), new { id }, variants);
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

