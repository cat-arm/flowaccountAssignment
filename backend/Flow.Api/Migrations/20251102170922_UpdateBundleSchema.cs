using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Flow.Api.Migrations
{
    /// <inheritdoc />
    public partial class UpdateBundleSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ItemId",
                table: "bundle_item");

            migrationBuilder.RenameColumn(
                name: "ItemType",
                table: "bundle_item",
                newName: "VariantId");

            migrationBuilder.AddColumn<decimal>(
                name: "Price",
                table: "bundle_item",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "BundleSetQuantity",
                table: "bundle",
                type: "INTEGER",
                nullable: false,
                defaultValue: 1);

            migrationBuilder.AddColumn<string>(
                name: "DiscountType",
                table: "bundle",
                type: "TEXT",
                maxLength: 20,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "DiscountValue",
                table: "bundle",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_bundle_item_VariantId",
                table: "bundle_item",
                column: "VariantId");

            migrationBuilder.AddForeignKey(
                name: "FK_bundle_item_product_variant_VariantId",
                table: "bundle_item",
                column: "VariantId",
                principalTable: "product_variant",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_bundle_item_product_variant_VariantId",
                table: "bundle_item");

            migrationBuilder.DropIndex(
                name: "IX_bundle_item_VariantId",
                table: "bundle_item");

            migrationBuilder.DropColumn(
                name: "Price",
                table: "bundle_item");

            migrationBuilder.DropColumn(
                name: "BundleSetQuantity",
                table: "bundle");

            migrationBuilder.DropColumn(
                name: "DiscountType",
                table: "bundle");

            migrationBuilder.DropColumn(
                name: "DiscountValue",
                table: "bundle");

            migrationBuilder.RenameColumn(
                name: "VariantId",
                table: "bundle_item",
                newName: "ItemType");

            migrationBuilder.AddColumn<int>(
                name: "ItemId",
                table: "bundle_item",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }
    }
}
