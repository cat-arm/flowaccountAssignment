using Flow.Api.Domain.Entities;
using Flow.Api.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Flow.Api.Infrastructure;

public class FlowDbContext : DbContext
{
    public FlowDbContext(DbContextOptions<FlowDbContext> options) : base(options)
    {
    }

    public DbSet<ProductMaster> ProductMasters { get; set; }
    public DbSet<VariantOption> VariantOptions { get; set; }
    public DbSet<VariantOptionValue> VariantOptionValues { get; set; }
    public DbSet<ProductVariant> ProductVariants { get; set; }
    public DbSet<ProductVariantOptionValue> ProductVariantOptionValues { get; set; }
    public DbSet<Bundle> Bundles { get; set; }
    public DbSet<BundleItem> BundleItems { get; set; }
    public DbSet<StockMovement> StockMovements { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ProductMaster
        modelBuilder.Entity<ProductMaster>(entity =>
        {
            entity.ToTable("product_master");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
            entity.Property(e => e.Active).HasDefaultValue(true);
            entity.HasIndex(e => e.Name);
        });

        // VariantOption
        modelBuilder.Entity<VariantOption>(entity =>
        {
            entity.ToTable("variant_option");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.HasOne(e => e.ProductMaster)
                .WithMany(p => p.VariantOptions)
                .HasForeignKey(e => e.ProductMasterId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => e.ProductMasterId);
        });

        // VariantOptionValue
        modelBuilder.Entity<VariantOptionValue>(entity =>
        {
            entity.ToTable("variant_option_value");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Value).IsRequired().HasMaxLength(100);
            entity.HasOne(e => e.VariantOption)
                .WithMany(o => o.VariantOptionValues)
                .HasForeignKey(e => e.VariantOptionId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => e.VariantOptionId);
        });

        // ProductVariant
        modelBuilder.Entity<ProductVariant>(entity =>
        {
            entity.ToTable("product_variant");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Sku).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Price).HasColumnType("decimal(18,2)");
            entity.Property(e => e.Active).HasDefaultValue(true);
            entity.HasOne(e => e.ProductMaster)
                .WithMany(p => p.ProductVariants)
                .HasForeignKey(e => e.ProductMasterId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(e => e.Sku).IsUnique();
            entity.HasIndex(e => e.ProductMasterId);
        });

        // ProductVariantOptionValue
        modelBuilder.Entity<ProductVariantOptionValue>(entity =>
        {
            entity.ToTable("product_variant_option_value");
            entity.HasKey(e => e.Id);
            entity.HasOne(e => e.ProductVariant)
                .WithMany(v => v.ProductVariantOptionValues)
                .HasForeignKey(e => e.ProductVariantId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.VariantOption)
                .WithMany()
                .HasForeignKey(e => e.VariantOptionId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(e => e.VariantOptionValue)
                .WithMany()
                .HasForeignKey(e => e.VariantOptionValueId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => new { e.ProductVariantId, e.VariantOptionId }).IsUnique();
            entity.HasIndex(e => e.ProductVariantId);
        });

        // Bundle
        modelBuilder.Entity<Bundle>(entity =>
        {
            entity.ToTable("bundle");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
            entity.Property(e => e.BundlePrice).HasColumnType("decimal(18,2)");
            entity.Property(e => e.DiscountType).HasMaxLength(20);
            entity.Property(e => e.DiscountValue).HasColumnType("decimal(18,2)");
            entity.Property(e => e.BundleSetQuantity).HasDefaultValue(1);
            entity.Property(e => e.Active).HasDefaultValue(true);
            entity.HasIndex(e => e.Name);
        });

        // BundleItem
        modelBuilder.Entity<BundleItem>(entity =>
        {
            entity.ToTable("bundle_item", t => t.HasCheckConstraint("CK_BundleItem_Qty", "Qty > 0"));
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Price).HasColumnType("decimal(18,2)");
            entity.Property(e => e.Qty).IsRequired();
            entity.HasOne(e => e.Bundle)
                .WithMany(b => b.BundleItems)
                .HasForeignKey(e => e.BundleId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Variant)
                .WithMany()
                .HasForeignKey(e => e.VariantId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => e.BundleId);
            entity.HasIndex(e => e.VariantId);
        });

        // StockMovement
        modelBuilder.Entity<StockMovement>(entity =>
        {
            entity.ToTable("stock_movement");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.RefType).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Reason).IsRequired().HasMaxLength(255);
            entity.HasOne(e => e.Variant)
                .WithMany(v => v.StockMovements)
                .HasForeignKey(e => e.VariantId)
                .OnDelete(DeleteBehavior.Restrict);
            entity.HasIndex(e => e.VariantId);
            entity.HasIndex(e => new { e.RefType, e.RefId });
        });
    }
}

