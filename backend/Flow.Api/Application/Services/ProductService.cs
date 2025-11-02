using AutoMapper;
using AutoMapper.QueryableExtensions;
using Flow.Api.Application.Constants;
using Flow.Api.Application.DTOs;
using Flow.Api.Domain.Entities;
using Flow.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Flow.Api.Application.Services;

public class ProductService : IProductService
{
    private readonly FlowDbContext _context;
    private readonly IMapper _mapper;

    public ProductService(FlowDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<PagedResult<ProductDto>> GetProductsAsync(string? search, bool? showLowStock, bool? showSoldOut, int pageNumber, int pageSize)
    {
        var query = _context.ProductMasters.AsQueryable();

        // Search filter (AND with other filters)
        if (!string.IsNullOrWhiteSpace(search))
        {
            var searchLower = search.ToLower();
            query = query.Where(p => p.Name.ToLower().Contains(searchLower) || 
                                    (p.Description != null && p.Description.ToLower().Contains(searchLower)));
        }

        // Stock filter: showLowStock and showSoldOut use OR logic
        // Filter products that have variants matching the criteria
        // Note: HasValue checks if the nullable bool has a value, Value gets the actual bool value
        if (showLowStock.HasValue && showLowStock.Value && showSoldOut.HasValue && showSoldOut.Value)
        {
            // Show products that have variants with low stock OR sold out
            query = query.Where(p => p.ProductVariants.Any(v => v.StockQty < StockConstants.LowStockThreshold || v.StockQty == 0));
        }
        else if (showLowStock.HasValue && showLowStock.Value)
        {
            // Show products that have variants with low stock (but not sold out)
            query = query.Where(p => p.ProductVariants.Any(v => v.StockQty < StockConstants.LowStockThreshold && v.StockQty > 0));
        }
        else if (showSoldOut.HasValue && showSoldOut.Value)
        {
            // Show products that have variants that are sold out
            query = query.Where(p => p.ProductVariants.Any(v => v.StockQty == 0));
        }

        var totalCount = await query.CountAsync();
        var products = await query
            .Include(p => p.VariantOptions)
                .ThenInclude(o => o.VariantOptionValues)
            .Include(p => p.ProductVariants)
            .OrderBy(p => p.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var productDtos = _mapper.Map<List<ProductDto>>(products);
        
        // Compute IsLowStock for all variants
        foreach (var productDto in productDtos)
        {
            if (productDto.ProductVariants != null)
            {
                foreach (var variant in productDto.ProductVariants)
                {
                    variant.IsLowStock = variant.StockQty < StockConstants.LowStockThreshold;
                }
            }
        }

        return new PagedResult<ProductDto>
        {
            Data = productDtos,
            TotalCount = totalCount,
            PageNumber = pageNumber,
            PageSize = pageSize
        };
    }

    public async Task<ProductDto?> GetProductByIdAsync(int id)
    {
        var product = await _context.ProductMasters
            .Include(p => p.VariantOptions)
                .ThenInclude(o => o.VariantOptionValues)
            .Include(p => p.ProductVariants)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (product == null)
            return null;
            
        var productDto = _mapper.Map<ProductDto>(product);
        
        // Compute IsLowStock for all variants
        if (productDto.ProductVariants != null)
        {
            foreach (var variant in productDto.ProductVariants)
            {
                variant.IsLowStock = variant.StockQty < StockConstants.LowStockThreshold;
            }
        }
        
        return productDto;
    }

    public async Task<ProductDto> CreateProductAsync(CreateProductRequest request)
    {
        var product = new ProductMaster
        {
            Name = request.Name,
            Description = request.Description,
            Active = request.Active,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.ProductMasters.Add(product);
        await _context.SaveChangesAsync();

        // Create variant options
        if (request.VariantOptions != null && request.VariantOptions.Any())
        {
            foreach (var optReq in request.VariantOptions)
            {
                var option = new VariantOption
                {
                    ProductMasterId = product.Id,
                    Name = optReq.Name
                };
                _context.VariantOptions.Add(option);
                await _context.SaveChangesAsync();

                // Create option values
                foreach (var valueStr in optReq.Values)
                {
                    var value = new VariantOptionValue
                    {
                        VariantOptionId = option.Id,
                        Value = valueStr
                    };
                    _context.VariantOptionValues.Add(value);
                }
            }
            await _context.SaveChangesAsync();
        }

        // Create variants
        if (request.Variants != null && request.Variants.Any())
        {
            await CreateVariantsForProduct(product.Id, request.Variants);
        }

        await _context.SaveChangesAsync();
        await _context.Entry(product).ReloadAsync();

        return _mapper.Map<ProductDto>(product);
    }

    public async Task<ProductDto?> UpdateProductAsync(int id, UpdateProductRequest request)
    {
        var product = await _context.ProductMasters.FindAsync(id);
        if (product == null)
            return null;

        if (!string.IsNullOrWhiteSpace(request.Name))
            product.Name = request.Name;

        if (request.Description != null)
            product.Description = request.Description;

        if (request.Active.HasValue)
            product.Active = request.Active.Value;

        product.UpdatedAt = DateTime.UtcNow;

        // Update variant options (simple upsert - add new ones)
        if (request.VariantOptions != null && request.VariantOptions.Any())
        {
            foreach (var optReq in request.VariantOptions)
            {
                var existingOption = await _context.VariantOptions
                    .FirstOrDefaultAsync(o => o.ProductMasterId == id && o.Name == optReq.Name);

                if (existingOption == null)
                {
                    existingOption = new VariantOption
                    {
                        ProductMasterId = id,
                        Name = optReq.Name
                    };
                    _context.VariantOptions.Add(existingOption);
                    await _context.SaveChangesAsync();
                }

                // Update values
                foreach (var valueStr in optReq.Values)
                {
                    var existingValue = await _context.VariantOptionValues
                        .FirstOrDefaultAsync(v => v.VariantOptionId == existingOption.Id && v.Value == valueStr);

                    if (existingValue == null)
                    {
                        _context.VariantOptionValues.Add(new VariantOptionValue
                        {
                            VariantOptionId = existingOption.Id,
                            Value = valueStr
                        });
                    }
                }
            }
            await _context.SaveChangesAsync();
        }

        await _context.SaveChangesAsync();
        await _context.Entry(product).ReloadAsync();

        var productDto = _mapper.Map<ProductDto>(product);
        
        // Compute IsLowStock for all variants
        if (productDto.ProductVariants != null)
        {
            foreach (var variant in productDto.ProductVariants)
            {
                variant.IsLowStock = variant.StockQty < StockConstants.LowStockThreshold;
            }
        }
        
        return productDto;
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        var product = await _context.ProductMasters.FindAsync(id);
        if (product == null)
            return false;

        // Soft delete
        product.Active = false;
        product.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<List<ProductVariantDto>> BulkCreateVariantsAsync(int productId, BulkCreateVariantsRequest request)
    {
        var product = await _context.ProductMasters
            .Include(p => p.VariantOptions)
                .ThenInclude(o => o.VariantOptionValues)
            .FirstOrDefaultAsync(p => p.Id == productId);

        if (product == null)
            throw new InvalidOperationException($"Product with ID {productId} not found");

        var createdVariants = new List<ProductVariantDto>();

        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            foreach (var variantReq in request.Variants)
            {
                // Check SKU uniqueness
                var existingVariant = await _context.ProductVariants
                    .FirstOrDefaultAsync(v => v.Sku == variantReq.Sku);

                if (existingVariant != null)
                    throw new InvalidOperationException($"SKU '{variantReq.Sku}' already exists");

                // Build variant label from option map
                var variantLabel = BuildVariantLabel(variantReq.OptionMap);

                var variant = new ProductVariant
                {
                    ProductMasterId = productId,
                    Sku = variantReq.Sku,
                    Price = variantReq.Price,
                    StockQty = variantReq.StockQty,
                    VariantLabel = variantLabel,
                    Active = true
                };

                _context.ProductVariants.Add(variant);
                await _context.SaveChangesAsync();

                // Link option values
                if (variantReq.OptionMap != null)
                {
                    foreach (var kvp in variantReq.OptionMap)
                    {
                        var option = product.VariantOptions.FirstOrDefault(o => o.Name == kvp.Key);
                        if (option == null)
                            continue;

                        var optionValue = option.VariantOptionValues.FirstOrDefault(v => v.Value == kvp.Value);
                        if (optionValue == null)
                            continue;

                        _context.ProductVariantOptionValues.Add(new ProductVariantOptionValue
                        {
                            ProductVariantId = variant.Id,
                            VariantOptionId = option.Id,
                            VariantOptionValueId = optionValue.Id
                        });
                    }
                }

                var variantDto = _mapper.Map<ProductVariantDto>(variant);
                variantDto.IsLowStock = variantDto.StockQty < StockConstants.LowStockThreshold;
                createdVariants.Add(variantDto);
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return createdVariants;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    private async Task CreateVariantsForProduct(int productId, List<CreateProductVariantRequest> variantRequests)
    {
        var product = await _context.ProductMasters
            .Include(p => p.VariantOptions)
                .ThenInclude(o => o.VariantOptionValues)
            .FirstOrDefaultAsync(p => p.Id == productId);

        if (product == null)
            return;

        foreach (var variantReq in variantRequests)
        {
            // Check SKU uniqueness
            var existing = await _context.ProductVariants
                .FirstOrDefaultAsync(v => v.Sku == variantReq.Sku);

            if (existing != null)
                continue; // Skip duplicates

            var variantLabel = BuildVariantLabel(variantReq.OptionMap);

            var variant = new ProductVariant
            {
                ProductMasterId = productId,
                Sku = variantReq.Sku,
                Price = variantReq.Price,
                StockQty = variantReq.StockQty,
                VariantLabel = variantLabel,
                Active = true
            };

            _context.ProductVariants.Add(variant);
            await _context.SaveChangesAsync();

            // Link option values
            if (variantReq.OptionMap != null)
            {
                foreach (var kvp in variantReq.OptionMap)
                {
                    var option = product.VariantOptions.FirstOrDefault(o => o.Name == kvp.Key);
                    if (option == null)
                        continue;

                    var optionValue = option.VariantOptionValues.FirstOrDefault(v => v.Value == kvp.Value);
                    if (optionValue == null)
                        continue;

                    _context.ProductVariantOptionValues.Add(new ProductVariantOptionValue
                    {
                        ProductVariantId = variant.Id,
                        VariantOptionId = option.Id,
                        VariantOptionValueId = optionValue.Id
                    });
                }
            }
        }

        await _context.SaveChangesAsync();
    }

    private static string BuildVariantLabel(Dictionary<string, string>? optionMap)
    {
        if (optionMap == null || !optionMap.Any())
            return string.Empty;

        return string.Join(", ", optionMap.Values);
    }
}

