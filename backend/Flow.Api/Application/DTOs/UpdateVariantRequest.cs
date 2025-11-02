namespace Flow.Api.Application.DTOs;

public class UpdateVariantRequest
{
    public decimal? Price { get; set; }
    public int? StockQty { get; set; }
    public bool? Active { get; set; }
}

