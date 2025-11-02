namespace Flow.Api.Domain.Entities;

public class ProductVariant
{
    public int Id { get; set; }
    public int ProductMasterId { get; set; }
    public string Sku { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQty { get; set; }
    public string? VariantLabel { get; set; }
    public bool Active { get; set; } = true;

    // Navigation properties
    public ProductMaster ProductMaster { get; set; } = null!;
    public ICollection<ProductVariantOptionValue> ProductVariantOptionValues { get; set; } = new List<ProductVariantOptionValue>();
    public ICollection<StockMovement> StockMovements { get; set; } = new List<StockMovement>();
}

