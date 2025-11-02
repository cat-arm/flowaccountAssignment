using Flow.Api.Application.DTOs;

namespace Flow.Api.Application.Services;

public interface IBundleService
{
    Task<PagedResult<BundleDto>> GetBundlesAsync(string? search, int pageNumber, int pageSize);
    Task<BundleDto?> GetBundleByIdAsync(int id);
    Task<BundleDto> CreateBundleAsync(CreateBundleRequest request);
    Task<BundleDto?> UpdateBundleAsync(int id, UpdateBundleRequest request);
    Task<bool> DeleteBundleAsync(int id);
    Task<int> GetBundleStockAsync(int bundleId, int? warehouseId = null);
    Task ReserveBundleAsync(int bundleId, ReserveBundleRequest request);
}

