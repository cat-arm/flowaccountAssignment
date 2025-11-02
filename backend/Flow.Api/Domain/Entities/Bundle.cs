namespace Flow.Api.Domain.Entities;

public class Bundle
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal BundlePrice { get; set; }
    public string? DiscountType { get; set; } // "PERCENT" or "CONSTANT"
    public decimal? DiscountValue { get; set; }
    public int BundleSetQuantity { get; set; } = 1;
    public bool Active { get; set; } = true;

    // Navigation properties
    public ICollection<BundleItem> BundleItems { get; set; } = new List<BundleItem>();
}

