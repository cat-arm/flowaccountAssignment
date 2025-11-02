namespace Flow.Api.Application.DTOs;

public class BulkCreateVariantsRequest
{
    public List<CreateProductVariantRequest> Variants { get; set; } = new();
}

