namespace Flow.Api.Application.DTOs;

public class UpdateBundleRequest
{
    public string? Name { get; set; }
    public string? DiscountType { get; set; } // "PERCENT" or "CONSTANT"
    public decimal? DiscountValue { get; set; }
    public int? BundleSetQuantity { get; set; }
    public bool? Active { get; set; }
    public List<CreateBundleItemRequest>? Items { get; set; }
}

