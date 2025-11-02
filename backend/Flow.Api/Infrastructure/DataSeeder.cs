using Flow.Api.Domain.Entities;

namespace Flow.Api.Infrastructure;

public static class DataSeeder
{
    public static void SeedData(FlowDbContext context)
    {
        if (context.ProductMasters.Any())
        {
            return; // Already seeded
        }

        // Product 1: T-Shirt
        var tShirt = new ProductMaster
        {
            Name = "T-Shirt",
            Description = "Comfortable cotton t-shirt",
            Active = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        context.ProductMasters.Add(tShirt);
        context.SaveChanges();

        // T-Shirt Options: Color and Size
        var colorOption = new VariantOption { ProductMasterId = tShirt.Id, Name = "Color" };
        var sizeOption = new VariantOption { ProductMasterId = tShirt.Id, Name = "Size" };
        context.VariantOptions.AddRange(colorOption, sizeOption);
        context.SaveChanges();

        // Color Values: Red, Blue
        var redValue = new VariantOptionValue { VariantOptionId = colorOption.Id, Value = "Red" };
        var blueValue = new VariantOptionValue { VariantOptionId = colorOption.Id, Value = "Blue" };
        context.VariantOptionValues.AddRange(redValue, blueValue);
        context.SaveChanges();

        // Size Values: S, M
        var sValue = new VariantOptionValue { VariantOptionId = sizeOption.Id, Value = "S" };
        var mValue = new VariantOptionValue { VariantOptionId = sizeOption.Id, Value = "M" };
        context.VariantOptionValues.AddRange(sValue, mValue);
        context.SaveChanges();

        // T-Shirt Variants
        var variants = new[]
        {
            new ProductVariant
            {
                ProductMasterId = tShirt.Id,
                Sku = "TS-RED-S",
                Price = 299m,
                StockQty = 10,
                VariantLabel = "Red, S",
                Active = true
            },
            new ProductVariant
            {
                ProductMasterId = tShirt.Id,
                Sku = "TS-RED-M",
                Price = 299m,
                StockQty = 5,
                VariantLabel = "Red, M",
                Active = true
            },
            new ProductVariant
            {
                ProductMasterId = tShirt.Id,
                Sku = "TS-BLUE-S",
                Price = 299m,
                StockQty = 8,
                VariantLabel = "Blue, S",
                Active = true
            },
            new ProductVariant
            {
                ProductMasterId = tShirt.Id,
                Sku = "TS-BLUE-M",
                Price = 299m,
                StockQty = 12,
                VariantLabel = "Blue, M",
                Active = true
            }
        };
        context.ProductVariants.AddRange(variants);
        context.SaveChanges();

        // Link variant option values
        var variantOptionMaps = new[]
        {
            new { VariantIndex = 0, OptionId = colorOption.Id, ValueId = redValue.Id },
            new { VariantIndex = 0, OptionId = sizeOption.Id, ValueId = sValue.Id },
            new { VariantIndex = 1, OptionId = colorOption.Id, ValueId = redValue.Id },
            new { VariantIndex = 1, OptionId = sizeOption.Id, ValueId = mValue.Id },
            new { VariantIndex = 2, OptionId = colorOption.Id, ValueId = blueValue.Id },
            new { VariantIndex = 2, OptionId = sizeOption.Id, ValueId = sValue.Id },
            new { VariantIndex = 3, OptionId = colorOption.Id, ValueId = blueValue.Id },
            new { VariantIndex = 3, OptionId = sizeOption.Id, ValueId = mValue.Id }
        };

        foreach (var map in variantOptionMaps)
        {
            context.ProductVariantOptionValues.Add(new ProductVariantOptionValue
            {
                ProductVariantId = variants[map.VariantIndex].Id,
                VariantOptionId = map.OptionId,
                VariantOptionValueId = map.ValueId
            });
        }
        context.SaveChanges();

        // Product 2: Jeans
        var jeans = new ProductMaster
        {
            Name = "Jeans",
            Description = "Classic denim jeans",
            Active = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        context.ProductMasters.Add(jeans);
        context.SaveChanges();

        var jeansSizeOption = new VariantOption { ProductMasterId = jeans.Id, Name = "Size" };
        context.VariantOptions.Add(jeansSizeOption);
        context.SaveChanges();

        var jeansLValue = new VariantOptionValue { VariantOptionId = jeansSizeOption.Id, Value = "L" };
        var jeansXLValue = new VariantOptionValue { VariantOptionId = jeansSizeOption.Id, Value = "XL" };
        context.VariantOptionValues.AddRange(jeansLValue, jeansXLValue);
        context.SaveChanges();

        var jeansVariants = new[]
        {
            new ProductVariant
            {
                ProductMasterId = jeans.Id,
                Sku = "JEANS-L",
                Price = 899m,
                StockQty = 15,
                VariantLabel = "L",
                Active = true
            },
            new ProductVariant
            {
                ProductMasterId = jeans.Id,
                Sku = "JEANS-XL",
                Price = 899m,
                StockQty = 20,
                VariantLabel = "XL",
                Active = true
            }
        };
        context.ProductVariants.AddRange(jeansVariants);
        context.SaveChanges();

        context.ProductVariantOptionValues.AddRange(
            new ProductVariantOptionValue
            {
                ProductVariantId = jeansVariants[0].Id,
                VariantOptionId = jeansSizeOption.Id,
                VariantOptionValueId = jeansLValue.Id
            },
            new ProductVariantOptionValue
            {
                ProductVariantId = jeansVariants[1].Id,
                VariantOptionId = jeansSizeOption.Id,
                VariantOptionValueId = jeansXLValue.Id
            }
        );
        context.SaveChanges();

        // Bundle 1: Back-to-School Set (using VARIANT items)
        var backToSchoolBundle = new Bundle
        {
            Name = "Back-to-School Set",
            BundlePrice = 999m,
            BundleSetQuantity = 1,
            Active = true
        };
        context.Bundles.Add(backToSchoolBundle);
        context.SaveChanges();

        var variant1 = variants[0]; // TS-RED-S
        var variant2 = jeansVariants[0]; // JEANS-L
        
        context.BundleItems.AddRange(
            new BundleItem
            {
                BundleId = backToSchoolBundle.Id,
                VariantId = variant1.Id,
                Qty = 1,
                Price = variant1.Price
            },
            new BundleItem
            {
                BundleId = backToSchoolBundle.Id,
                VariantId = variant2.Id,
                Qty = 1,
                Price = variant2.Price
            }
        );
        context.SaveChanges();

        // Bundle 2: Summer Combo (using VARIANT items only)
        var summerCombo = new Bundle
        {
            Name = "Summer Combo",
            BundlePrice = 1299m,
            BundleSetQuantity = 1,
            Active = true
        };
        context.Bundles.Add(summerCombo);
        context.SaveChanges();

        var variant3 = variants[0]; // Use first T-Shirt variant
        var variant4 = jeansVariants[1]; // JEANS-XL
        
        context.BundleItems.AddRange(
            new BundleItem
            {
                BundleId = summerCombo.Id,
                VariantId = variant3.Id,
                Qty = 2,
                Price = variant3.Price
            },
            new BundleItem
            {
                BundleId = summerCombo.Id,
                VariantId = variant4.Id,
                Qty = 1,
                Price = variant4.Price
            }
        );
        context.SaveChanges();

        // Generate more products and variants for pagination testing (enough for 2 pages)
        var productNames = new[]
        {
            "Polo Shirt", "Hoodie", "Jacket", "Sweater", "Shorts", "Pants", "Dress", "Skirt",
            "Running Shoes", "Sneakers", "Boots", "Sandals"
        };

        var random = new Random(42); // Fixed seed for consistency
        var allVariantsList = new List<ProductVariant>();
        var allVariantsListForBundles = new List<ProductVariant>();

        // Add existing variants to the list
        allVariantsList.AddRange(variants);
        allVariantsList.AddRange(jeansVariants);
        allVariantsListForBundles.AddRange(variants);
        allVariantsListForBundles.AddRange(jeansVariants);

        // Generate products with variants (enough for pagination testing - about 2 pages)
        for (int i = 0; i < productNames.Length; i++)
        {
            var product = new ProductMaster
            {
                Name = productNames[i],
                Description = $"High-quality {productNames[i].ToLower()}",
                Active = true,
                CreatedAt = DateTime.UtcNow.AddDays(-random.Next(1, 365)),
                UpdatedAt = DateTime.UtcNow.AddDays(-random.Next(1, 30))
            };
            context.ProductMasters.Add(product);
            context.SaveChanges();

            // Add variant options (Size or Color)
            var hasColor = random.Next(0, 2) == 0;
            var hasSize = random.Next(0, 2) == 0 || !hasColor;

            VariantOption? currentColorOption = null;
            VariantOption? currentSizeOption = null;

            if (hasColor)
            {
                currentColorOption = new VariantOption { ProductMasterId = product.Id, Name = "Color" };
                context.VariantOptions.Add(currentColorOption);
                context.SaveChanges();

                var colors = new[] { "Black", "White", "Red", "Blue", "Green", "Gray", "Navy", "Brown" };
                var selectedColors = colors.OrderBy(x => random.Next()).Take(random.Next(2, 5)).ToList();
                var colorValues = new List<VariantOptionValue>();

                foreach (var color in selectedColors)
                {
                    var colorVal = new VariantOptionValue { VariantOptionId = currentColorOption.Id, Value = color };
                    colorValues.Add(colorVal);
                }
                context.VariantOptionValues.AddRange(colorValues);
                context.SaveChanges();
            }

            if (hasSize)
            {
                currentSizeOption = new VariantOption { ProductMasterId = product.Id, Name = "Size" };
                context.VariantOptions.Add(currentSizeOption);
                context.SaveChanges();

                var sizes = new[] { "XS", "S", "M", "L", "XL", "XXL" };
                var selectedSizes = sizes.OrderBy(x => random.Next()).Take(random.Next(2, 5)).ToList();
                var sizeValues = new List<VariantOptionValue>();

                foreach (var size in selectedSizes)
                {
                    var sizeVal = new VariantOptionValue { VariantOptionId = currentSizeOption.Id, Value = size };
                    sizeValues.Add(sizeVal);
                }
                context.VariantOptionValues.AddRange(sizeValues);
                context.SaveChanges();
            }

            // Generate variants for this product
            var productVariants = new List<ProductVariant>();
            var variantOptionMappings = new List<(int variantIndex, int optionId, int valueId)>();
            var prefix = productNames[i].Substring(0, Math.Min(3, productNames[i].Length)).ToUpper();

            if (hasColor && hasSize && currentColorOption != null && currentSizeOption != null)
            {
                var colorVals = context.VariantOptionValues.Where(v => v.VariantOptionId == currentColorOption.Id).ToList();
                var sizeVals = context.VariantOptionValues.Where(v => v.VariantOptionId == currentSizeOption.Id).ToList();

                int variantIndex = 0;
                foreach (var colorVal in colorVals)
                {
                    foreach (var sizeVal in sizeVals)
                    {
                        var sku = $"{prefix}-{colorVal.Value.Substring(0, 3).ToUpper()}-{sizeVal.Value}";
                        var variant = new ProductVariant
                        {
                            ProductMasterId = product.Id,
                            Sku = sku,
                            Price = (decimal)(random.Next(100, 2000) * 10) / 10,
                            StockQty = random.Next(0, 50),
                            VariantLabel = $"{colorVal.Value}, {sizeVal.Value}",
                            Active = random.Next(0, 10) > 0 // 90% active
                        };
                        productVariants.Add(variant);

                        // Store mappings to link after save
                        variantOptionMappings.Add((variantIndex, currentColorOption.Id, colorVal.Id));
                        variantOptionMappings.Add((variantIndex, currentSizeOption.Id, sizeVal.Id));
                        variantIndex++;
                    }
                }
            }
            else if (hasColor && currentColorOption != null)
            {
                var colorVals = context.VariantOptionValues.Where(v => v.VariantOptionId == currentColorOption.Id).ToList();
                int variantIndex = 0;
                foreach (var colorVal in colorVals)
                {
                    var sku = $"{prefix}-{colorVal.Value.Substring(0, Math.Min(3, colorVal.Value.Length)).ToUpper()}";
                    var variant = new ProductVariant
                    {
                        ProductMasterId = product.Id,
                        Sku = sku,
                        Price = (decimal)(random.Next(100, 2000) * 10) / 10,
                        StockQty = random.Next(0, 50),
                        VariantLabel = colorVal.Value,
                        Active = random.Next(0, 10) > 0
                    };
                    productVariants.Add(variant);

                    variantOptionMappings.Add((variantIndex, currentColorOption.Id, colorVal.Id));
                    variantIndex++;
                }
            }
            else if (hasSize && currentSizeOption != null)
            {
                var sizeVals = context.VariantOptionValues.Where(v => v.VariantOptionId == currentSizeOption.Id).ToList();
                int variantIndex = 0;
                foreach (var sizeVal in sizeVals)
                {
                    var sku = $"{prefix}-{sizeVal.Value}";
                    var variant = new ProductVariant
                    {
                        ProductMasterId = product.Id,
                        Sku = sku,
                        Price = (decimal)(random.Next(100, 2000) * 10) / 10,
                        StockQty = random.Next(0, 50),
                        VariantLabel = sizeVal.Value,
                        Active = random.Next(0, 10) > 0
                    };
                    productVariants.Add(variant);

                    variantOptionMappings.Add((variantIndex, currentSizeOption.Id, sizeVal.Id));
                    variantIndex++;
                }
            }
            else
            {
                // Single variant
                var variant = new ProductVariant
                {
                    ProductMasterId = product.Id,
                    Sku = $"{prefix}-001",
                    Price = (decimal)(random.Next(100, 2000) * 10) / 10,
                    StockQty = random.Next(0, 50),
                    VariantLabel = "",
                    Active = true
                };
                productVariants.Add(variant);
            }

            // Save variants first to get IDs
            context.ProductVariants.AddRange(productVariants);
            context.SaveChanges();

            // Now link option values with the actual variant IDs
            // Note: After SaveChanges(), EF Core automatically populates the Id property
            foreach (var mapping in variantOptionMappings)
            {
                var variant = productVariants[mapping.variantIndex];
                if (variant.Id > 0)
                {
                    // Verify that the option and value exist in the database
                    var optionExists = context.VariantOptions.Any(o => o.Id == mapping.optionId);
                    var valueExists = context.VariantOptionValues.Any(v => v.Id == mapping.valueId);
                    
                    if (optionExists && valueExists)
                    {
                        context.ProductVariantOptionValues.Add(new ProductVariantOptionValue
                        {
                            ProductVariantId = variant.Id,
                            VariantOptionId = mapping.optionId,
                            VariantOptionValueId = mapping.valueId
                        });
                    }
                }
            }
            if (variantOptionMappings.Any())
            {
                context.SaveChanges();
            }

            allVariantsList.AddRange(productVariants);
            allVariantsListForBundles.AddRange(productVariants);
        }

        // Generate 20 more bundles
        var bundleNames = new[]
        {
            "Winter Essentials", "Summer Collection", "Athletic Pack", "Business Casual", "Weekend Bundle",
            "Travel Set", "Workout Combo", "Formal Attire", "Casual Wear", "Outdoor Adventure",
            "Party Pack", "Office Essentials", "Beach Combo", "Gym Bundle", "Student Pack"
        };

        // Generate bundles (enough for about 2 pages with pageSize=10)
        for (int i = 0; i < bundleNames.Length; i++)
        {
            // Calculate bundle price from items (will be set after items are created)
            var bundleSetQuantity = random.Next(1, 4); // Random bundle set quantity between 1-3
            var bundle = new Bundle
            {
                Name = bundleNames[i],
                BundlePrice = 0m, // Will be calculated
                BundleSetQuantity = bundleSetQuantity,
                Active = random.Next(0, 10) > 0
            };
            context.Bundles.Add(bundle);
            context.SaveChanges();

            // Add 2-4 items to each bundle (only variants now)
            var itemCount = random.Next(2, 5);
            var bundleItems = new List<BundleItem>();
            decimal totalPrice = 0m;

            for (int j = 0; j < itemCount && allVariantsListForBundles.Any(); j++)
            {
                var variant = allVariantsListForBundles[random.Next(allVariantsListForBundles.Count)];
                var qty = random.Next(1, 4);
                
                bundleItems.Add(new BundleItem
                {
                    BundleId = bundle.Id,
                    VariantId = variant.Id,
                    Qty = qty,
                    Price = variant.Price
                });
                
                totalPrice += variant.Price * qty;
            }

            // Calculate final bundle price (total price * bundleSetQuantity)
            bundle.BundlePrice = totalPrice * bundleSetQuantity;
            context.Bundles.Update(bundle);
            
            context.BundleItems.AddRange(bundleItems);
            context.SaveChanges();
        }
    }
}

