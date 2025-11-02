using Flow.Api.Application.DTOs;

namespace Flow.Api.Application.Services;

public interface IVariantService
{
    Task<PagedResult<ProductVariantDto>> GetVariantsAsync(string? search, bool? showLowStock, bool? showSoldOut, int pageNumber, int pageSize);
    Task<ProductVariantDto?> GetVariantByIdAsync(int id);
    Task<ProductVariantDto?> UpdateVariantAsync(int id, UpdateVariantRequest request);
    Task AdjustStockAsync(int variantId, AdjustStockRequest request);
}

