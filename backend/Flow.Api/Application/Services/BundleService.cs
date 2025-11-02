using AutoMapper;
using Flow.Api.Application.DTOs;
using Flow.Api.Domain.Entities;
using Flow.Api.Domain.Enums;
using Flow.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Flow.Api.Application.Services;

public class BundleService : IBundleService
{
    private readonly FlowDbContext _context;
    private readonly IMapper _mapper;

    public BundleService(FlowDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<PagedResult<BundleDto>> GetBundlesAsync(string? search, int pageNumber, int pageSize)
    {
        var query = _context.Bundles
            .Include(b => b.BundleItems)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var searchLower = search.ToLower();
            query = query.Where(b => b.Name.ToLower().Contains(searchLower));
        }

        var totalCount = await query.CountAsync();
        var bundles = await query
            .OrderBy(b => b.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var bundleDtos = await MapBundlesWithItemNames(bundles);

        return new PagedResult<BundleDto>
        {
            Data = bundleDtos,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }

    public async Task<BundleDto?> GetBundleByIdAsync(int id)
    {
        var bundle = await _context.Bundles
            .Include(b => b.BundleItems)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (bundle == null)
            return null;

        var bundleDto = _mapper.Map<BundleDto>(bundle);
        await PopulateItemNames(bundleDto);
        // Calculate stock sets
        bundleDto.StockSet = await CalculateBundleStockFromEntity(bundle);
        return bundleDto;
    }

    public async Task<BundleDto> CreateBundleAsync(CreateBundleRequest request)
    {
        // Calculate total price from items
        decimal totalPrice = 0;
        foreach (var itemReq in request.Items)
        {
            var variant = await _context.ProductVariants.FindAsync(itemReq.VariantId);
            if (variant == null)
                throw new InvalidOperationException($"Variant {itemReq.VariantId} not found");
            
            totalPrice += itemReq.Price * itemReq.Qty;
        }

        // Apply discount if provided
        decimal finalPrice = totalPrice;
        decimal discountAmount = 0;
        if (!string.IsNullOrEmpty(request.DiscountType) && request.DiscountValue.HasValue && request.DiscountValue.Value > 0)
        {
            if (request.DiscountType == "PERCENT")
            {
                discountAmount = totalPrice * (request.DiscountValue.Value / 100m);
            }
            else if (request.DiscountType == "CONSTANT")
            {
                discountAmount = request.DiscountValue.Value;
            }
            finalPrice = totalPrice - discountAmount;
        }

        // Multiply by bundle set quantity
        finalPrice = finalPrice * request.BundleSetQuantity;

        var bundle = new Bundle
        {
            Name = request.Name,
            BundlePrice = finalPrice,
            DiscountType = request.DiscountType,
            DiscountValue = request.DiscountValue,
            BundleSetQuantity = request.BundleSetQuantity,
            Active = request.Active
        };

        _context.Bundles.Add(bundle);
        await _context.SaveChangesAsync();

        // Add bundle items
        foreach (var itemReq in request.Items)
        {
            var variant = await _context.ProductVariants.FindAsync(itemReq.VariantId);
            if (variant == null)
                throw new InvalidOperationException($"Variant {itemReq.VariantId} not found");

            // Validate quantity doesn't exceed stock
            var totalQtyNeeded = itemReq.Qty * request.BundleSetQuantity;
            if (variant.StockQty < totalQtyNeeded)
                throw new InvalidOperationException(
                    $"Insufficient stock for variant {variant.Sku}. Available: {variant.StockQty}, Required: {totalQtyNeeded}");

            var item = new BundleItem
            {
                BundleId = bundle.Id,
                VariantId = itemReq.VariantId,
                Qty = itemReq.Qty,
                Price = itemReq.Price
            };
            _context.BundleItems.Add(item);
        }

        await _context.SaveChangesAsync();
        await _context.Entry(bundle).ReloadAsync();

        var bundleDto = _mapper.Map<BundleDto>(bundle);
        bundleDto.PriceAfterDiscount = finalPrice;
        await PopulateItemNames(bundleDto);
        // Calculate stock sets
        bundleDto.StockSet = await CalculateBundleStockFromEntity(bundle);
        return bundleDto;
    }

    public async Task<BundleDto?> UpdateBundleAsync(int id, UpdateBundleRequest request)
    {
        var bundle = await _context.Bundles
            .Include(b => b.BundleItems)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (bundle == null)
            return null;

        if (!string.IsNullOrWhiteSpace(request.Name))
            bundle.Name = request.Name;

        if (!string.IsNullOrEmpty(request.DiscountType))
            bundle.DiscountType = request.DiscountType;

        if (request.DiscountValue.HasValue)
            bundle.DiscountValue = request.DiscountValue.Value;

        if (request.BundleSetQuantity.HasValue)
            bundle.BundleSetQuantity = request.BundleSetQuantity.Value;

        if (request.Active.HasValue)
            bundle.Active = request.Active.Value;

        // Update items if provided
        if (request.Items != null)
        {
            // Calculate total price from items
            decimal totalPrice = 0;
            foreach (var itemReq in request.Items)
            {
                var variant = await _context.ProductVariants.FindAsync(itemReq.VariantId);
                if (variant == null)
                    throw new InvalidOperationException($"Variant {itemReq.VariantId} not found");
                
                totalPrice += itemReq.Price * itemReq.Qty;
            }

            // Apply discount if provided
            decimal finalPrice = totalPrice;
            decimal discountAmount = 0;
            if (!string.IsNullOrEmpty(bundle.DiscountType) && bundle.DiscountValue.HasValue && bundle.DiscountValue.Value > 0)
            {
                if (bundle.DiscountType == "PERCENT")
                {
                    discountAmount = totalPrice * (bundle.DiscountValue.Value / 100m);
                }
                else if (bundle.DiscountType == "CONSTANT")
                {
                    discountAmount = bundle.DiscountValue.Value;
                }
                finalPrice = totalPrice - discountAmount;
            }

            // Multiply by bundle set quantity
            finalPrice = finalPrice * bundle.BundleSetQuantity;
            bundle.BundlePrice = finalPrice;

            _context.BundleItems.RemoveRange(bundle.BundleItems);
            foreach (var itemReq in request.Items)
            {
                var variant = await _context.ProductVariants.FindAsync(itemReq.VariantId);
                if (variant == null)
                    throw new InvalidOperationException($"Variant {itemReq.VariantId} not found");

                // Validate quantity doesn't exceed stock
                var totalQtyNeeded = itemReq.Qty * bundle.BundleSetQuantity;
                if (variant.StockQty < totalQtyNeeded)
                    throw new InvalidOperationException(
                        $"Insufficient stock for variant {variant.Sku}. Available: {variant.StockQty}, Required: {totalQtyNeeded}");

                _context.BundleItems.Add(new BundleItem
                {
                    BundleId = bundle.Id,
                    VariantId = itemReq.VariantId,
                    Qty = itemReq.Qty,
                    Price = itemReq.Price
                });
            }
        }

        await _context.SaveChangesAsync();
        await _context.Entry(bundle).ReloadAsync();

        var bundleDto = _mapper.Map<BundleDto>(bundle);
        await PopulateItemNames(bundleDto);
        // Calculate stock sets
        bundleDto.StockSet = await CalculateBundleStockFromEntity(bundle);
        return bundleDto;
    }

    public async Task<bool> DeleteBundleAsync(int id)
    {
        var bundle = await _context.Bundles.FindAsync(id);
        if (bundle == null)
            return false;

        // Soft delete
        bundle.Active = false;
        await _context.SaveChangesAsync();

        return true;
    }

    /// <summary>
    /// Computes bundle stock based on the algorithm:
    /// bundle_stock = MIN( floor(stock_i / qty_i) for all items )
    /// For MASTER itemType: sum all active variants' stocks for that master (simple policy)
    /// warehouseId parameter is optional and ignored if no warehouses are implemented
    /// </summary>
    public async Task<int> GetBundleStockAsync(int bundleId, int? warehouseId = null)
    {
        var bundle = await _context.Bundles
            .Include(b => b.BundleItems)
            .FirstOrDefaultAsync(b => b.Id == bundleId);

        if (bundle == null)
            throw new InvalidOperationException($"Bundle with ID {bundleId} not found");

        var stockQuantities = new List<int>();

        foreach (var item in bundle.BundleItems)
        {
            var variant = await _context.ProductVariants
                .FirstOrDefaultAsync(v => v.Id == item.VariantId && v.Active);

            int availableStock = variant != null ? variant.StockQty : 0;

            // Calculate how many bundle sets can be made from this variant
            // Each bundle set needs item.Qty of this variant
            // Example: item.Qty = 2, bundleSetQuantity = 1, each set needs 2 units
            // If stock = 15, item.Qty = 2, then maxSets = floor(15 / 2) = 7 sets
            // We don't multiply by bundleSetQuantity here because item.Qty is already per bundle set
            if (item.Qty == 0)
                continue;
                
            var maxSetsFromThisItem = availableStock / item.Qty;
            stockQuantities.Add(maxSetsFromThisItem);
        }

        if (!stockQuantities.Any())
            return 0;

        return stockQuantities.Min();
    }

    public async Task ReserveBundleAsync(int bundleId, ReserveBundleRequest request)
    {
        var bundle = await _context.Bundles
            .Include(b => b.BundleItems)
            .FirstOrDefaultAsync(b => b.Id == bundleId);

        if (bundle == null)
            throw new InvalidOperationException($"Bundle with ID {bundleId} not found");

        if (!bundle.Active)
            throw new InvalidOperationException("Bundle is not active");

        // Check available stock first
        var availableStock = await GetBundleStockAsync(bundleId);
        if (availableStock < request.Qty)
        {
            throw new InvalidOperationException(
                $"Insufficient bundle stock. Available: {availableStock}, Requested: {request.Qty}");
        }

        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            var stockMovements = new List<StockMovement>();

            foreach (var item in bundle.BundleItems)
            {
                var variant = await _context.ProductVariants
                    .FirstOrDefaultAsync(v => v.Id == item.VariantId && v.Active);

                if (variant == null)
                    throw new InvalidOperationException($"Variant {item.VariantId} not found or inactive");

                // Calculate total quantity needed: item.Qty * bundle.BundleSetQuantity * request.Qty
                // item.Qty is per bundle set, bundle.BundleSetQuantity is how many sets, request.Qty is how many bundles
                var qtyToReserve = item.Qty * bundle.BundleSetQuantity * request.Qty;
                if (variant.StockQty < qtyToReserve)
                    throw new InvalidOperationException(
                        $"Insufficient stock for variant {variant.Sku}. Available: {variant.StockQty}, Required: {qtyToReserve}");

                variant.StockQty -= qtyToReserve;

                stockMovements.Add(new StockMovement
                {
                    VariantId = variant.Id,
                    RefType = "BUNDLE_RESERVE",
                    RefId = bundleId,
                    QtyDelta = -qtyToReserve,
                    Reason = $"Bundle reservation: {bundle.Name}",
                    CreatedAt = DateTime.UtcNow
                });
            }

            _context.StockMovements.AddRange(stockMovements);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    private async Task<List<BundleDto>> MapBundlesWithItemNames(List<Bundle> bundles)
    {
        var dtos = _mapper.Map<List<BundleDto>>(bundles);
        foreach (var dto in dtos)
        {
            await PopulateItemNames(dto);
            // Calculate stock sets for each bundle using the bundle entity
            var bundle = bundles.FirstOrDefault(b => b.Id == dto.Id);
            if (bundle != null)
            {
                dto.StockSet = await CalculateBundleStockFromEntity(bundle);
            }
            else
            {
                dto.StockSet = 0;
            }
        }
        return dtos;
    }

    private async Task<int> CalculateBundleStockFromEntity(Bundle bundle)
    {
        if (bundle.BundleItems == null || !bundle.BundleItems.Any())
            return 0;

        var stockQuantities = new List<int>();

        foreach (var item in bundle.BundleItems)
        {
            var variant = await _context.ProductVariants
                .FirstOrDefaultAsync(v => v.Id == item.VariantId && v.Active);

            int availableStock = variant != null ? variant.StockQty : 0;

            // Calculate how many bundle sets can be made from this variant
            // Each bundle set needs item.Qty of this variant
            if (item.Qty == 0)
                continue;
                
            var maxSetsFromThisItem = availableStock / item.Qty;
            stockQuantities.Add(maxSetsFromThisItem);
        }

        if (!stockQuantities.Any())
            return 0;

        return stockQuantities.Min();
    }

    private async Task PopulateItemNames(BundleDto bundleDto)
    {
        if (bundleDto.Items == null)
            return;

        foreach (var item in bundleDto.Items)
        {
            var variant = await _context.ProductVariants
                .Include(v => v.ProductMaster)
                .FirstOrDefaultAsync(v => v.Id == item.VariantId);
            
            if (variant != null)
            {
                item.VariantName = $"{variant.ProductMaster.Name} - {variant.Sku}";
                item.VariantSku = variant.Sku;
                item.StockQty = variant.StockQty;
            }
            else
            {
                item.VariantName = "Unknown";
            }
        }

        // Calculate price after discount
        if (!string.IsNullOrEmpty(bundleDto.DiscountType) && bundleDto.DiscountValue.HasValue && bundleDto.DiscountValue.Value > 0)
        {
            bundleDto.PriceAfterDiscount = bundleDto.BundlePrice;
        }
    }
}

