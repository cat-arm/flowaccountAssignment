using Flow.Api.Application.Constants;
using Microsoft.AspNetCore.Mvc;

namespace Flow.Api.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SettingsController : ControllerBase
{
    /// <summary>
    /// Get stock threshold settings
    /// </summary>
    [HttpGet("stock")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    public ActionResult<object> GetStockSettings()
    {
        return Ok(new
        {
            lowStockThreshold = StockConstants.LowStockThreshold
        });
    }
}

