using AutoMapper;
using Flow.Api.Application.Constants;
using Flow.Api.Application.DTOs;
using Flow.Api.Domain.Entities;
using Flow.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Flow.Api.Application.Services;

public class VariantService : IVariantService
{
    private readonly FlowDbContext _context;
    private readonly IMapper _mapper;

    public VariantService(FlowDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<PagedResult<ProductVariantDto>> GetVariantsAsync(string? search, bool? showLowStock, bool? showSoldOut, int pageNumber, int pageSize)
    {
        var query = _context.ProductVariants
            .Include(v => v.ProductMaster)
            .AsQueryable();

        // Search filter (AND with other filters)
        if (!string.IsNullOrWhiteSpace(search))
        {
            var searchLower = search.ToLower();
            query = query.Where(v => v.Sku.ToLower().Contains(searchLower) || 
                                    v.ProductMaster.Name.ToLower().Contains(searchLower) ||
                                    (v.VariantLabel != null && v.VariantLabel.ToLower().Contains(searchLower)));
        }

        // Stock filter: showLowStock and showSoldOut use OR logic
        // Note: HasValue checks if the nullable bool has a value, Value gets the actual bool value
        if (showLowStock.HasValue && showLowStock.Value && showSoldOut.HasValue && showSoldOut.Value)
        {
            // Show both low stock OR sold out
            query = query.Where(v => v.StockQty < StockConstants.LowStockThreshold || v.StockQty == 0);
        }
        else if (showLowStock.HasValue && showLowStock.Value)
        {
            // Show only low stock (but not sold out)
            query = query.Where(v => v.StockQty < StockConstants.LowStockThreshold && v.StockQty > 0);
        }
        else if (showSoldOut.HasValue && showSoldOut.Value)
        {
            // Show only sold out
            query = query.Where(v => v.StockQty == 0);
        }

        var totalCount = await query.CountAsync();
        var variants = await query
            .OrderBy(v => v.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var variantDtos = _mapper.Map<List<ProductVariantDto>>(variants);
        
        // Compute IsLowStock for each variant
        foreach (var dto in variantDtos)
        {
            dto.IsLowStock = dto.StockQty < StockConstants.LowStockThreshold;
        }

        return new PagedResult<ProductVariantDto>
        {
            Data = variantDtos,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }

    public async Task<ProductVariantDto?> GetVariantByIdAsync(int id)
    {
        var variant = await _context.ProductVariants
            .Include(v => v.ProductMaster)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (variant == null)
            return null;

        var dto = _mapper.Map<ProductVariantDto>(variant);
        dto.IsLowStock = dto.StockQty < StockConstants.LowStockThreshold;
        return dto;
    }

    public async Task<ProductVariantDto?> UpdateVariantAsync(int id, UpdateVariantRequest request)
    {
        var variant = await _context.ProductVariants.FindAsync(id);
        if (variant == null)
            return null;

        if (request.Price.HasValue)
            variant.Price = request.Price.Value;

        if (request.StockQty.HasValue)
            variant.StockQty = request.StockQty.Value;

        if (request.Active.HasValue)
            variant.Active = request.Active.Value;

        await _context.SaveChangesAsync();
        await _context.Entry(variant).ReloadAsync();

        var dto = _mapper.Map<ProductVariantDto>(variant);
        dto.IsLowStock = dto.StockQty < StockConstants.LowStockThreshold;
        return dto;
    }

    public async Task AdjustStockAsync(int variantId, AdjustStockRequest request)
    {
        var variant = await _context.ProductVariants.FindAsync(variantId);
        if (variant == null)
            throw new InvalidOperationException($"Variant with ID {variantId} not found");

        var oldStock = variant.StockQty;
        variant.StockQty += request.Delta;

        if (variant.StockQty < 0)
            throw new InvalidOperationException($"Insufficient stock. Current: {oldStock}, Delta: {request.Delta}");

        // Record stock movement
        var movement = new StockMovement
        {
            VariantId = variantId,
            QtyDelta = request.Delta,
            Reason = request.Reason,
            RefType = "ADJUSTMENT",
            CreatedAt = DateTime.UtcNow
        };

        _context.StockMovements.Add(movement);
        await _context.SaveChangesAsync();
    }
}

