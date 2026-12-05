using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace Dotnetable.Migrations.MySql.Migrations
{
    /// <inheritdoc />
    public partial class PriceRules : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "PriceRuleManaged",
                table: "VendorProducts",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "PriceRuleUsesStock",
                table: "VendorProducts",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "UnruledReferencePrice",
                table: "VendorProducts",
                type: "decimal(18,4)",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "PriceRuleManaged",
                table: "ProductVariants",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "PriceRuleUsesStock",
                table: "ProductVariants",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "UnruledCompareAtPrice",
                table: "ProductVariants",
                type: "decimal(18,4)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "UnruledCompareAtPriceUsd",
                table: "ProductVariants",
                type: "decimal(18,4)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "UnruledReferencePrice",
                table: "ProductVariants",
                type: "decimal(18,4)",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "PriceRules",
                columns: table => new
                {
                    PriceRuleID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    WebsiteID = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    Kind = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    Percent = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    Priority = table.Column<int>(type: "int", nullable: false),
                    ApplyWithOther = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    StartsOn = table.Column<DateTime>(type: "datetime", nullable: true),
                    EndsOn = table.Column<DateTime>(type: "datetime", nullable: true),
                    ProductCategoryID = table.Column<int>(type: "int", nullable: true),
                    BrandID = table.Column<int>(type: "int", nullable: true),
                    SupplierID = table.Column<int>(type: "int", nullable: true),
                    VendorID = table.Column<int>(type: "int", nullable: true),
                    ProductID = table.Column<int>(type: "int", nullable: true),
                    StockBelow = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PriceRules", x => x.PriceRuleID);
                    table.ForeignKey(
                        name: "FK_PriceRules_Brands",
                        column: x => x.BrandID,
                        principalTable: "Brands",
                        principalColumn: "BrandID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_PriceRules_ProductCategories",
                        column: x => x.ProductCategoryID,
                        principalTable: "ProductCategories",
                        principalColumn: "ProductCategoryID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_PriceRules_Products",
                        column: x => x.ProductID,
                        principalTable: "Products",
                        principalColumn: "ProductID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_PriceRules_Suppliers",
                        column: x => x.SupplierID,
                        principalTable: "Suppliers",
                        principalColumn: "SupplierID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_PriceRules_Vendors",
                        column: x => x.VendorID,
                        principalTable: "Vendors",
                        principalColumn: "VendorID",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_PriceRules_Websites",
                        column: x => x.WebsiteID,
                        principalTable: "Websites",
                        principalColumn: "WebsiteID");
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "PriceRuleSiteStates",
                columns: table => new
                {
                    WebsiteID = table.Column<int>(type: "int", nullable: false),
                    AppliedOn = table.Column<DateTime>(type: "datetime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PriceRuleSiteStates", x => x.WebsiteID);
                    table.ForeignKey(
                        name: "FK_PriceRuleSiteStates_Websites",
                        column: x => x.WebsiteID,
                        principalTable: "Websites",
                        principalColumn: "WebsiteID");
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_PriceRules_BrandID",
                table: "PriceRules",
                column: "BrandID");

            migrationBuilder.CreateIndex(
                name: "IX_PriceRules_ProductCategoryID",
                table: "PriceRules",
                column: "ProductCategoryID");

            migrationBuilder.CreateIndex(
                name: "IX_PriceRules_ProductID",
                table: "PriceRules",
                column: "ProductID");

            migrationBuilder.CreateIndex(
                name: "IX_PriceRules_SupplierID",
                table: "PriceRules",
                column: "SupplierID");

            migrationBuilder.CreateIndex(
                name: "IX_PriceRules_VendorID",
                table: "PriceRules",
                column: "VendorID");

            migrationBuilder.CreateIndex(
                name: "IX_PriceRules_WebsiteID",
                table: "PriceRules",
                column: "WebsiteID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PriceRules");

            migrationBuilder.DropTable(
                name: "PriceRuleSiteStates");

            migrationBuilder.DropColumn(
                name: "PriceRuleManaged",
                table: "VendorProducts");

            migrationBuilder.DropColumn(
                name: "PriceRuleUsesStock",
                table: "VendorProducts");

            migrationBuilder.DropColumn(
                name: "UnruledReferencePrice",
                table: "VendorProducts");

            migrationBuilder.DropColumn(
                name: "PriceRuleManaged",
                table: "ProductVariants");

            migrationBuilder.DropColumn(
                name: "PriceRuleUsesStock",
                table: "ProductVariants");

            migrationBuilder.DropColumn(
                name: "UnruledCompareAtPrice",
                table: "ProductVariants");

            migrationBuilder.DropColumn(
                name: "UnruledCompareAtPriceUsd",
                table: "ProductVariants");

            migrationBuilder.DropColumn(
                name: "UnruledReferencePrice",
                table: "ProductVariants");
        }
    }
}
