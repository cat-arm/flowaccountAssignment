namespace Flow.Api.Application.DTOs;

public class UpdateProductRequest
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public bool? Active { get; set; }
    public List<CreateVariantOptionRequest>? VariantOptions { get; set; }
}

