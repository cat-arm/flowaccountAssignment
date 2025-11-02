using Flow.Api.Application.DTOs;

namespace Flow.Api.Application.Services;

public interface IProductService
{
    Task<PagedResult<ProductDto>> GetProductsAsync(string? search, bool? showLowStock, bool? showSoldOut, int pageNumber, int pageSize);
    Task<ProductDto?> GetProductByIdAsync(int id);
    Task<ProductDto> CreateProductAsync(CreateProductRequest request);
    Task<ProductDto?> UpdateProductAsync(int id, UpdateProductRequest request);
    Task<bool> DeleteProductAsync(int id);
    Task<List<ProductVariantDto>> BulkCreateVariantsAsync(int productId, BulkCreateVariantsRequest request);
}

