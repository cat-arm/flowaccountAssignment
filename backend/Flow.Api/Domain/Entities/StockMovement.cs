namespace Flow.Api.Domain.Entities;

public class StockMovement
{
    public int Id { get; set; }
    public string RefType { get; set; } = string.Empty;
    public int? RefId { get; set; }
    public int VariantId { get; set; }
    public int QtyDelta { get; set; }
    public string Reason { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public ProductVariant Variant { get; set; } = null!;
}

