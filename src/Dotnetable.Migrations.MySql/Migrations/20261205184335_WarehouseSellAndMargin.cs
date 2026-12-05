using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace Dotnetable.Migrations.MySql.Migrations
{
    /// <inheritdoc />
    public partial class WarehouseSellAndMargin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "MarginAmount",
                table: "VendorProducts",
                type: "decimal(18,4)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "MarginPercent",
                table: "VendorProducts",
                type: "decimal(18,4)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "PurchaseCost",
                table: "VendorProducts",
                type: "decimal(18,4)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "MarginAmount",
                table: "ProductVariants",
                type: "decimal(18,4)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "MarginPercent",
                table: "ProductVariants",
                type: "decimal(18,4)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "PurchaseCost",
                table: "ProductVariants",
                type: "decimal(18,4)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateTable(
                name: "OrderWarehouseReservations",
                columns: table => new
                {
                    OrderWarehouseReservationID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    OrderID = table.Column<int>(type: "int", nullable: false),
                    WarehouseID = table.Column<int>(type: "int", nullable: false),
                    ProductVariantID = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderWarehouseReservations", x => x.OrderWarehouseReservationID);
                    table.ForeignKey(
                        name: "FK_OrderWarehouseReservations_Orders",
                        column: x => x.OrderID,
                        principalTable: "Orders",
                        principalColumn: "OrderID");
                    table.ForeignKey(
                        name: "FK_OrderWarehouseReservations_ProductVariants",
                        column: x => x.ProductVariantID,
                        principalTable: "ProductVariants",
                        principalColumn: "ProductVariantID");
                    table.ForeignKey(
                        name: "FK_OrderWarehouseReservations_Warehouses",
                        column: x => x.WarehouseID,
                        principalTable: "Warehouses",
                        principalColumn: "WarehouseID");
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_OrderWarehouseReservations_ProductVariantID",
                table: "OrderWarehouseReservations",
                column: "ProductVariantID");

            migrationBuilder.CreateIndex(
                name: "IX_OrderWarehouseReservations_WarehouseID",
                table: "OrderWarehouseReservations",
                column: "WarehouseID");

            migrationBuilder.CreateIndex(
                name: "UQ_OrderWarehouseReservations_Order_Warehouse_Variant",
                table: "OrderWarehouseReservations",
                columns: new[] { "OrderID", "WarehouseID", "ProductVariantID" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderWarehouseReservations");

            migrationBuilder.DropColumn(
                name: "MarginAmount",
                table: "VendorProducts");

            migrationBuilder.DropColumn(
                name: "MarginPercent",
                table: "VendorProducts");

            migrationBuilder.DropColumn(
                name: "PurchaseCost",
                table: "VendorProducts");

            migrationBuilder.DropColumn(
                name: "MarginAmount",
                table: "ProductVariants");

            migrationBuilder.DropColumn(
                name: "MarginPercent",
                table: "ProductVariants");

            migrationBuilder.DropColumn(
                name: "PurchaseCost",
                table: "ProductVariants");
        }
    }
}
