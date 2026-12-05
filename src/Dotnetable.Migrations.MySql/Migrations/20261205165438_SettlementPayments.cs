using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace Dotnetable.Migrations.MySql.Migrations
{
    /// <inheritdoc />
    public partial class SettlementPayments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "PaidAmount",
                table: "Settlements",
                type: "decimal(18,4)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateTable(
                name: "SettlementPayments",
                columns: table => new
                {
                    SettlementPaymentID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    WebsiteID = table.Column<int>(type: "int", nullable: false),
                    PartyKind = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    PartyId = table.Column<int>(type: "int", nullable: false),
                    CurrencyCode = table.Column<string>(type: "char(3)", unicode: false, fixedLength: true, maxLength: 3, nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    OutstandingBefore = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    OutstandingAfter = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    BankAccountID = table.Column<int>(type: "int", nullable: true),
                    PaymentRefNumber = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    Note = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true),
                    CreatedByMemberID = table.Column<int>(type: "int", nullable: true),
                    PaidAt = table.Column<DateTime>(type: "datetime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SettlementPayments", x => x.SettlementPaymentID);
                    table.ForeignKey(
                        name: "FK_SettlementPayments_BankAccounts",
                        column: x => x.BankAccountID,
                        principalTable: "BankAccounts",
                        principalColumn: "BankAccountID");
                    table.ForeignKey(
                        name: "FK_SettlementPayments_Currencies",
                        column: x => x.CurrencyCode,
                        principalTable: "Currencies",
                        principalColumn: "CurrencyCode");
                    table.ForeignKey(
                        name: "FK_SettlementPayments_Members",
                        column: x => x.CreatedByMemberID,
                        principalTable: "Members",
                        principalColumn: "MemberID");
                    table.ForeignKey(
                        name: "FK_SettlementPayments_Websites",
                        column: x => x.WebsiteID,
                        principalTable: "Websites",
                        principalColumn: "WebsiteID");
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "SettlementPaymentAllocations",
                columns: table => new
                {
                    SettlementPaymentAllocationID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    SettlementPaymentID = table.Column<int>(type: "int", nullable: false),
                    SettlementID = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,4)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SettlementPaymentAllocations", x => x.SettlementPaymentAllocationID);
                    table.ForeignKey(
                        name: "FK_SettlementPaymentAllocations_SettlementPayments",
                        column: x => x.SettlementPaymentID,
                        principalTable: "SettlementPayments",
                        principalColumn: "SettlementPaymentID");
                    table.ForeignKey(
                        name: "FK_SettlementPaymentAllocations_Settlements",
                        column: x => x.SettlementID,
                        principalTable: "Settlements",
                        principalColumn: "SettlementID");
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_SettlementPaymentAllocations_SettlementID",
                table: "SettlementPaymentAllocations",
                column: "SettlementID");

            migrationBuilder.CreateIndex(
                name: "IX_SettlementPaymentAllocations_SettlementPaymentID",
                table: "SettlementPaymentAllocations",
                column: "SettlementPaymentID");

            migrationBuilder.CreateIndex(
                name: "IX_SettlementPayments_BankAccountID",
                table: "SettlementPayments",
                column: "BankAccountID");

            migrationBuilder.CreateIndex(
                name: "IX_SettlementPayments_CreatedByMemberID",
                table: "SettlementPayments",
                column: "CreatedByMemberID");

            migrationBuilder.CreateIndex(
                name: "IX_SettlementPayments_CurrencyCode",
                table: "SettlementPayments",
                column: "CurrencyCode");

            migrationBuilder.CreateIndex(
                name: "IX_SettlementPayments_Party",
                table: "SettlementPayments",
                columns: new[] { "WebsiteID", "PartyKind", "PartyId" });

            migrationBuilder.CreateIndex(
                name: "IX_SettlementPayments_WebsiteID",
                table: "SettlementPayments",
                column: "WebsiteID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SettlementPaymentAllocations");

            migrationBuilder.DropTable(
                name: "SettlementPayments");

            migrationBuilder.DropColumn(
                name: "PaidAmount",
                table: "Settlements");
        }
    }
}
