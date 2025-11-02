namespace Flow.Api.Domain.Entities;

public class ProductMaster
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool Active { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public ICollection<VariantOption> VariantOptions { get; set; } = new List<VariantOption>();
    public ICollection<ProductVariant> ProductVariants { get; set; } = new List<ProductVariant>();
}

