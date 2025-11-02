namespace Flow.Api.Domain.Entities;

public class VariantOption
{
    public int Id { get; set; }
    public int ProductMasterId { get; set; }
    public string Name { get; set; } = string.Empty;

    // Navigation properties
    public ProductMaster ProductMaster { get; set; } = null!;
    public ICollection<VariantOptionValue> VariantOptionValues { get; set; } = new List<VariantOptionValue>();
}

