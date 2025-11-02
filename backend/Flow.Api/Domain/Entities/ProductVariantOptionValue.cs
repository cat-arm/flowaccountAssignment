namespace Flow.Api.Domain.Entities;

public class ProductVariantOptionValue
{
    public int Id { get; set; }
    public int ProductVariantId { get; set; }
    public int VariantOptionId { get; set; }
    public int VariantOptionValueId { get; set; }

    // Navigation properties
    public ProductVariant ProductVariant { get; set; } = null!;
    public VariantOption VariantOption { get; set; } = null!;
    public VariantOptionValue VariantOptionValue { get; set; } = null!;
}

