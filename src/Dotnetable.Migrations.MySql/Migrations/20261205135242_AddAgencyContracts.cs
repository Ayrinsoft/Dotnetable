using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace Dotnetable.Migrations.MySql.Migrations
{
    /// <inheritdoc />
    public partial class AddAgencyContracts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AgencyContracts",
                columns: table => new
                {
                    AgencyContractID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    ClientWebsiteID = table.Column<int>(type: "int", nullable: false),
                    ContractNumber = table.Column<string>(type: "varchar(32)", maxLength: 32, nullable: false),
                    Kind = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    Title = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    Status = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                    EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                    SaleAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SaleCurrencyCode = table.Column<string>(type: "char(3)", fixedLength: true, maxLength: 3, nullable: false),
                    CostAmount = table.Column<decimal>(type: "decimal(18,4)", nullable: false),
                    CostCurrencyCode = table.Column<string>(type: "char(3)", fixedLength: true, maxLength: 3, nullable: false),
                    FxRateToSale = table.Column<decimal>(type: "decimal(18,6)", nullable: false),
                    CostInSaleCurrency = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IncludeSupport = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    SupportEndDate = table.Column<DateOnly>(type: "date", nullable: true),
                    TermYears = table.Column<byte>(type: "tinyint unsigned", nullable: true),
                    DomainName = table.Column<string>(type: "varchar(253)", maxLength: 253, nullable: true),
                    ExternalReference = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: true),
                    Notes = table.Column<string>(type: "varchar(2000)", maxLength: 2000, nullable: true),
                    PaymentNoticeDays = table.Column<int>(type: "int", nullable: false, defaultValue: 7),
                    RenewalNoticeDays = table.Column<int>(type: "int", nullable: false, defaultValue: 30),
                    ReportToTax = table.Column<bool>(type: "tinyint(1)", nullable: false, defaultValue: true),
                    RecognitionEventGroupId = table.Column<Guid>(type: "char(36)", nullable: true),
                    CostPaymentEventGroupId = table.Column<Guid>(type: "char(36)", nullable: true),
                    CostSettledAt = table.Column<DateTime>(type: "datetime", nullable: true),
                    CreatedByMemberID = table.Column<int>(type: "int", nullable: true),
                    CreatedAt = table.Column<DateTime>(type: "datetime", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "datetime", nullable: false),
                    CancelledAt = table.Column<DateTime>(type: "datetime", nullable: true),
                    CancelReason = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AgencyContracts", x => x.AgencyContractID);
                    table.ForeignKey(
                        name: "FK_AgencyContracts_CostCurrency",
                        column: x => x.CostCurrencyCode,
                        principalTable: "Currencies",
                        principalColumn: "CurrencyCode");
                    table.ForeignKey(
                        name: "FK_AgencyContracts_Members_CreatedByMemberID",
                        column: x => x.CreatedByMemberID,
                        principalTable: "Members",
                        principalColumn: "MemberID");
                    table.ForeignKey(
                        name: "FK_AgencyContracts_SaleCurrency",
                        column: x => x.SaleCurrencyCode,
                        principalTable: "Currencies",
                        principalColumn: "CurrencyCode");
                    table.ForeignKey(
                        name: "FK_AgencyContracts_Websites",
                        column: x => x.ClientWebsiteID,
                        principalTable: "Websites",
                        principalColumn: "WebsiteID");
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AgencyContractInstallments",
                columns: table => new
                {
                    AgencyContractInstallmentID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    AgencyContractID = table.Column<int>(type: "int", nullable: false),
                    Sequence = table.Column<int>(type: "int", nullable: false),
                    DueDate = table.Column<DateOnly>(type: "date", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PaidAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    PaidAt = table.Column<DateTime>(type: "datetime", nullable: true),
                    Note = table.Column<string>(type: "varchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AgencyContractInstallments", x => x.AgencyContractInstallmentID);
                    table.ForeignKey(
                        name: "FK_AgencyContractInstallments_AgencyContracts",
                        column: x => x.AgencyContractID,
                        principalTable: "AgencyContracts",
                        principalColumn: "AgencyContractID",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "AgencyContractReminders",
                columns: table => new
                {
                    AgencyContractReminderID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    AgencyContractID = table.Column<int>(type: "int", nullable: false),
                    AgencyContractInstallmentID = table.Column<int>(type: "int", nullable: false),
                    Kind = table.Column<byte>(type: "tinyint unsigned", nullable: false),
                    ThresholdDays = table.Column<int>(type: "int", nullable: false),
                    SentAt = table.Column<DateTime>(type: "datetime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AgencyContractReminders", x => x.AgencyContractReminderID);
                    table.ForeignKey(
                        name: "FK_AgencyContractReminders_AgencyContracts",
                        column: x => x.AgencyContractID,
                        principalTable: "AgencyContracts",
                        principalColumn: "AgencyContractID",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_AgencyContractInstallments_AgencyContractID_Sequence",
                table: "AgencyContractInstallments",
                columns: new[] { "AgencyContractID", "Sequence" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AgencyContractInstallments_DueDate",
                table: "AgencyContractInstallments",
                column: "DueDate");

            migrationBuilder.CreateIndex(
                name: "IX_AgencyContractReminders_Dedup",
                table: "AgencyContractReminders",
                columns: new[] { "AgencyContractID", "AgencyContractInstallmentID", "Kind", "ThresholdDays" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AgencyContracts_ClientWebsiteID",
                table: "AgencyContracts",
                column: "ClientWebsiteID");

            migrationBuilder.CreateIndex(
                name: "IX_AgencyContracts_ContractNumber",
                table: "AgencyContracts",
                column: "ContractNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AgencyContracts_CostCurrencyCode",
                table: "AgencyContracts",
                column: "CostCurrencyCode");

            migrationBuilder.CreateIndex(
                name: "IX_AgencyContracts_CreatedByMemberID",
                table: "AgencyContracts",
                column: "CreatedByMemberID");

            migrationBuilder.CreateIndex(
                name: "IX_AgencyContracts_SaleCurrencyCode",
                table: "AgencyContracts",
                column: "SaleCurrencyCode");

            migrationBuilder.CreateIndex(
                name: "IX_AgencyContracts_Status_EndDate",
                table: "AgencyContracts",
                columns: new[] { "Status", "EndDate" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AgencyContractInstallments");

            migrationBuilder.DropTable(
                name: "AgencyContractReminders");

            migrationBuilder.DropTable(
                name: "AgencyContracts");
        }
    }
}
