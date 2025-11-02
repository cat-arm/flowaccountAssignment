namespace Flow.Api.Domain.Entities;

public class VariantOptionValue
{
    public int Id { get; set; }
    public int VariantOptionId { get; set; }
    public string Value { get; set; } = string.Empty;

    // Navigation properties
    public VariantOption VariantOption { get; set; } = null!;
}

