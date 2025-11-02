namespace Flow.Api.Application.DTOs;

public class CreateBundleRequest
{
    public string Name { get; set; } = string.Empty;
    public string? DiscountType { get; set; } // "PERCENT" or "CONSTANT"
    public decimal? DiscountValue { get; set; }
    public int BundleSetQuantity { get; set; } = 1;
    public bool Active { get; set; } = true;
    public List<CreateBundleItemRequest> Items { get; set; } = new();
}

public class CreateBundleItemRequest
{
    public int VariantId { get; set; }
    public int Qty { get; set; }
    public decimal Price { get; set; }
}

