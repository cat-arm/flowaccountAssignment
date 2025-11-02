namespace Flow.Api.Application.DTOs;

public class BundleDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal BundlePrice { get; set; }
    public string? DiscountType { get; set; } // "PERCENT" or "CONSTANT"
    public decimal? DiscountValue { get; set; }
    public decimal? PriceAfterDiscount { get; set; }
    public int BundleSetQuantity { get; set; } = 1;
    public int? StockSet { get; set; } // Available bundle sets
    public bool Active { get; set; }
    public List<BundleItemDto>? Items { get; set; }
}

public class BundleItemDto
{
    public int Id { get; set; }
    public int VariantId { get; set; }
    public int Qty { get; set; }
    public decimal Price { get; set; }
    public string? VariantName { get; set; }
    public string? VariantSku { get; set; }
    public int? StockQty { get; set; }
}

