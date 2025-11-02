namespace Flow.Api.Application.DTOs;

public class CreateProductRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool Active { get; set; } = true;
    public List<CreateVariantOptionRequest>? VariantOptions { get; set; }
    public List<CreateProductVariantRequest>? Variants { get; set; }
}

public class CreateVariantOptionRequest
{
    public string Name { get; set; } = string.Empty;
    public List<string> Values { get; set; } = new();
}

public class CreateProductVariantRequest
{
    public string Sku { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQty { get; set; }
    public Dictionary<string, string>? OptionMap { get; set; }
}

