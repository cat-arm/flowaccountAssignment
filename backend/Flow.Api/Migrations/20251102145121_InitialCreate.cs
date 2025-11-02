using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Flow.Api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "bundle",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 255, nullable: false),
                    BundlePrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Active = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bundle", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "product_master",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 255, nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: true),
                    Active = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_product_master", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "bundle_item",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    BundleId = table.Column<int>(type: "INTEGER", nullable: false),
                    ItemType = table.Column<int>(type: "INTEGER", nullable: false),
                    ItemId = table.Column<int>(type: "INTEGER", nullable: false),
                    Qty = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_bundle_item", x => x.Id);
                    table.CheckConstraint("CK_BundleItem_Qty", "Qty > 0");
                    table.ForeignKey(
                        name: "FK_bundle_item_bundle_BundleId",
                        column: x => x.BundleId,
                        principalTable: "bundle",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "product_variant",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ProductMasterId = table.Column<int>(type: "INTEGER", nullable: false),
                    Sku = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StockQty = table.Column<int>(type: "INTEGER", nullable: false),
                    VariantLabel = table.Column<string>(type: "TEXT", nullable: true),
                    Active = table.Column<bool>(type: "INTEGER", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_product_variant", x => x.Id);
                    table.ForeignKey(
                        name: "FK_product_variant_product_master_ProductMasterId",
                        column: x => x.ProductMasterId,
                        principalTable: "product_master",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "variant_option",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ProductMasterId = table.Column<int>(type: "INTEGER", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_variant_option", x => x.Id);
                    table.ForeignKey(
                        name: "FK_variant_option_product_master_ProductMasterId",
                        column: x => x.ProductMasterId,
                        principalTable: "product_master",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "stock_movement",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    RefType = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    RefId = table.Column<int>(type: "INTEGER", nullable: true),
                    VariantId = table.Column<int>(type: "INTEGER", nullable: false),
                    QtyDelta = table.Column<int>(type: "INTEGER", nullable: false),
                    Reason = table.Column<string>(type: "TEXT", maxLength: 255, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_stock_movement", x => x.Id);
                    table.ForeignKey(
                        name: "FK_stock_movement_product_variant_VariantId",
                        column: x => x.VariantId,
                        principalTable: "product_variant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "variant_option_value",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    VariantOptionId = table.Column<int>(type: "INTEGER", nullable: false),
                    Value = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_variant_option_value", x => x.Id);
                    table.ForeignKey(
                        name: "FK_variant_option_value_variant_option_VariantOptionId",
                        column: x => x.VariantOptionId,
                        principalTable: "variant_option",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "product_variant_option_value",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ProductVariantId = table.Column<int>(type: "INTEGER", nullable: false),
                    VariantOptionId = table.Column<int>(type: "INTEGER", nullable: false),
                    VariantOptionValueId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_product_variant_option_value", x => x.Id);
                    table.ForeignKey(
                        name: "FK_product_variant_option_value_product_variant_ProductVariantId",
                        column: x => x.ProductVariantId,
                        principalTable: "product_variant",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_product_variant_option_value_variant_option_VariantOptionId",
                        column: x => x.VariantOptionId,
                        principalTable: "variant_option",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_product_variant_option_value_variant_option_value_VariantOptionValueId",
                        column: x => x.VariantOptionValueId,
                        principalTable: "variant_option_value",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_bundle_Name",
                table: "bundle",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_bundle_item_BundleId",
                table: "bundle_item",
                column: "BundleId");

            migrationBuilder.CreateIndex(
                name: "IX_product_master_Name",
                table: "product_master",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_product_variant_ProductMasterId",
                table: "product_variant",
                column: "ProductMasterId");

            migrationBuilder.CreateIndex(
                name: "IX_product_variant_Sku",
                table: "product_variant",
                column: "Sku",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_product_variant_option_value_ProductVariantId",
                table: "product_variant_option_value",
                column: "ProductVariantId");

            migrationBuilder.CreateIndex(
                name: "IX_product_variant_option_value_ProductVariantId_VariantOptionId",
                table: "product_variant_option_value",
                columns: new[] { "ProductVariantId", "VariantOptionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_product_variant_option_value_VariantOptionId",
                table: "product_variant_option_value",
                column: "VariantOptionId");

            migrationBuilder.CreateIndex(
                name: "IX_product_variant_option_value_VariantOptionValueId",
                table: "product_variant_option_value",
                column: "VariantOptionValueId");

            migrationBuilder.CreateIndex(
                name: "IX_stock_movement_RefType_RefId",
                table: "stock_movement",
                columns: new[] { "RefType", "RefId" });

            migrationBuilder.CreateIndex(
                name: "IX_stock_movement_VariantId",
                table: "stock_movement",
                column: "VariantId");

            migrationBuilder.CreateIndex(
                name: "IX_variant_option_ProductMasterId",
                table: "variant_option",
                column: "ProductMasterId");

            migrationBuilder.CreateIndex(
                name: "IX_variant_option_value_VariantOptionId",
                table: "variant_option_value",
                column: "VariantOptionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "bundle_item");

            migrationBuilder.DropTable(
                name: "product_variant_option_value");

            migrationBuilder.DropTable(
                name: "stock_movement");

            migrationBuilder.DropTable(
                name: "bundle");

            migrationBuilder.DropTable(
                name: "variant_option_value");

            migrationBuilder.DropTable(
                name: "product_variant");

            migrationBuilder.DropTable(
                name: "variant_option");

            migrationBuilder.DropTable(
                name: "product_master");
        }
    }
}
