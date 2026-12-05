using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace Dotnetable.Migrations.MySql.Migrations
{
    /// <inheritdoc />
    public partial class AgencyContractFinancingAndRenewal : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "AgencyContractID",
                table: "VatInvoices",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "ChargeInstallmentInterest",
                table: "AgencyContracts",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<decimal>(
                name: "FinancingAmount",
                table: "AgencyContracts",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "InterestRate",
                table: "AgencyContracts",
                type: "decimal(9,6)",
                nullable: false,
                defaultValue: 0.03m);

            migrationBuilder.AddColumn<bool>(
                name: "PricesIncludeTax",
                table: "AgencyContracts",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<decimal>(
                name: "RenewalCostAmount",
                table: "AgencyContracts",
                type: "decimal(18,4)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RenewalCostCurrencyCode",
                table: "AgencyContracts",
                type: "char(3)",
                fixedLength: true,
                maxLength: 3,
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "RenewalCostInSaleCurrency",
                table: "AgencyContracts",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "RenewalPriceSetAt",
                table: "AgencyContracts",
                type: "datetime",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "RenewalSaleAmount",
                table: "AgencyContracts",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "RenewalSaleCurrencyCode",
                table: "AgencyContracts",
                type: "char(3)",
                fixedLength: true,
                maxLength: 3,
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "RenewedFromContractID",
                table: "AgencyContracts",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "TaxAmount",
                table: "AgencyContracts",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "InterestAmount",
                table: "AgencyContractInstallments",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "PrincipalAmount",
                table: "AgencyContractInstallments",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "TaxAmount",
                table: "AgencyContractInstallments",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateTable(
                name: "AgencyContractTariffs",
                columns: table => new
                {
                    AgencyContractTariffID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Kind = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    Title = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    SaleAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SaleCurrencyCode = table.Column<string>(type: "char(3)", fixedLength: true, maxLength: 3, nullable: false),
                    CostAmount = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    CostCurrencyCode = table.Column<string>(type: "char(3)", fixedLength: true, maxLength: 3, nullable: false),
                    CostInSaleCurrency = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TermYears = table.Column<byte>(type: "tinyint unsigned", nullable: true),
                    IsFixed = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true),
                    Notes = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AgencyContractTariffs", x => x.AgencyContractTariffID);
                    table.ForeignKey(
                        name: "FK_AgencyContractTariffs_CostCurrency",
                        column: x => x.CostCurrencyCode,
                        principalTable: "Currencies",
                        principalColumn: "CurrencyCode");
                    table.ForeignKey(
                        name: "FK_AgencyContractTariffs_SaleCurrency",
                        column: x => x.SaleCurrencyCode,
                        principalTable: "Currencies",
                        principalColumn: "CurrencyCode");
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_VatInvoices_AgencyContractID",
                table: "VatInvoices",
                column: "AgencyContractID",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AgencyContracts_RenewedFromContractID",
                table: "AgencyContracts",
                column: "RenewedFromContractID");

            migrationBuilder.CreateIndex(
                name: "IX_AgencyContractTariffs_CostCurrencyCode",
                table: "AgencyContractTariffs",
                column: "CostCurrencyCode");

            migrationBuilder.CreateIndex(
                name: "IX_AgencyContractTariffs_Kind",
                table: "AgencyContractTariffs",
                columns: new[] { "Kind", "IsActive" });

            migrationBuilder.CreateIndex(
                name: "IX_AgencyContractTariffs_SaleCurrencyCode",
                table: "AgencyContractTariffs",
                column: "SaleCurrencyCode");

            migrationBuilder.AddForeignKey(
                name: "FK_AgencyContracts_RenewedFrom",
                table: "AgencyContracts",
                column: "RenewedFromContractID",
                principalTable: "AgencyContracts",
                principalColumn: "AgencyContractID");

            migrationBuilder.AddForeignKey(
                name: "FK_VatInvoices_AgencyContracts_AgencyContractID",
                table: "VatInvoices",
                column: "AgencyContractID",
                principalTable: "AgencyContracts",
                principalColumn: "AgencyContractID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AgencyContracts_RenewedFrom",
                table: "AgencyContracts");

            migrationBuilder.DropForeignKey(
                name: "FK_VatInvoices_AgencyContracts_AgencyContractID",
                table: "VatInvoices");

            migrationBuilder.DropTable(
                name: "AgencyContractTariffs");

            migrationBuilder.DropIndex(
                name: "IX_VatInvoices_AgencyContractID",
                table: "VatInvoices");

            migrationBuilder.DropIndex(
                name: "IX_AgencyContracts_RenewedFromContractID",
                table: "AgencyContracts");

            migrationBuilder.DropColumn(
                name: "AgencyContractID",
                table: "VatInvoices");

            migrationBuilder.DropColumn(
                name: "ChargeInstallmentInterest",
                table: "AgencyContracts");

            migrationBuilder.DropColumn(
                name: "FinancingAmount",
                table: "AgencyContracts");

            migrationBuilder.DropColumn(
                name: "InterestRate",
                table: "AgencyContracts");

            migrationBuilder.DropColumn(
                name: "PricesIncludeTax",
                table: "AgencyContracts");

            migrationBuilder.DropColumn(
                name: "RenewalCostAmount",
                table: "AgencyContracts");

            migrationBuilder.DropColumn(
                name: "RenewalCostCurrencyCode",
                table: "AgencyContracts");

            migrationBuilder.DropColumn(
                name: "RenewalCostInSaleCurrency",
                table: "AgencyContracts");

            migrationBuilder.DropColumn(
                name: "RenewalPriceSetAt",
                table: "AgencyContracts");

            migrationBuilder.DropColumn(
                name: "RenewalSaleAmount",
                table: "AgencyContracts");

            migrationBuilder.DropColumn(
                name: "RenewalSaleCurrencyCode",
                table: "AgencyContracts");

            migrationBuilder.DropColumn(
                name: "RenewedFromContractID",
                table: "AgencyContracts");

            migrationBuilder.DropColumn(
                name: "TaxAmount",
                table: "AgencyContracts");

            migrationBuilder.DropColumn(
                name: "InterestAmount",
                table: "AgencyContractInstallments");

            migrationBuilder.DropColumn(
                name: "PrincipalAmount",
                table: "AgencyContractInstallments");

            migrationBuilder.DropColumn(
                name: "TaxAmount",
                table: "AgencyContractInstallments");
        }
    }
}
