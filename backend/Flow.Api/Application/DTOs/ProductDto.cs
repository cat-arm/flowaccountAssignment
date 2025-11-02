namespace Flow.Api.Application.DTOs;

public class ProductDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool Active { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<VariantOptionDto>? VariantOptions { get; set; }
    public List<ProductVariantDto>? ProductVariants { get; set; }
}

public class VariantOptionDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<VariantOptionValueDto>? Values { get; set; }
}

public class VariantOptionValueDto
{
    public int Id { get; set; }
    public string Value { get; set; } = string.Empty;
}

public class ProductVariantDto
{
    public int Id { get; set; }
    public string Sku { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQty { get; set; }
    public string? VariantLabel { get; set; }
    public bool Active { get; set; }
    public bool IsLowStock { get; set; }
}

