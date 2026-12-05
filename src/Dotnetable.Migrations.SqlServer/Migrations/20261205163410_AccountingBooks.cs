using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Dotnetable.Migrations.SqlServer.Migrations
{
    /// <inheritdoc />
    public partial class AccountingBooks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "MoadianApiBase",
                table: "Websites",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MoadianFiscalId",
                table: "Websites",
                type: "nvarchar(22)",
                maxLength: 22,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MoadianToken",
                table: "Websites",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MoadianLastError",
                table: "VatInvoices",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MoadianReference",
                table: "VatInvoices",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "MoadianSentAt",
                table: "VatInvoices",
                type: "datetime",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "MoadianStatus",
                table: "VatInvoices",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<int>(
                name: "PartyId",
                table: "JournalEntryLines",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "PartyKind",
                table: "JournalEntryLines",
                type: "tinyint",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "MoadianApiBase",
                table: "Websites");

            migrationBuilder.DropColumn(
                name: "MoadianFiscalId",
                table: "Websites");

            migrationBuilder.DropColumn(
                name: "MoadianToken",
                table: "Websites");

            migrationBuilder.DropColumn(
                name: "MoadianLastError",
                table: "VatInvoices");

            migrationBuilder.DropColumn(
                name: "MoadianReference",
                table: "VatInvoices");

            migrationBuilder.DropColumn(
                name: "MoadianSentAt",
                table: "VatInvoices");

            migrationBuilder.DropColumn(
                name: "MoadianStatus",
                table: "VatInvoices");

            migrationBuilder.DropColumn(
                name: "PartyId",
                table: "JournalEntryLines");

            migrationBuilder.DropColumn(
                name: "PartyKind",
                table: "JournalEntryLines");
        }
    }
}
