namespace Flow.Api.Domain.Entities;

public class BundleItem
{
    public int Id { get; set; }
    public int BundleId { get; set; }
    public int VariantId { get; set; }
    public int Qty { get; set; }
    public decimal Price { get; set; }

    // Navigation properties
    public Bundle Bundle { get; set; } = null!;
    public ProductVariant Variant { get; set; } = null!;
}

