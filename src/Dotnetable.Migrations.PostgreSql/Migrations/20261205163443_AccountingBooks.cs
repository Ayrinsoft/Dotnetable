using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Dotnetable.Migrations.PostgreSql.Migrations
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
                type: "character varying(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MoadianFiscalId",
                table: "Websites",
                type: "character varying(22)",
                maxLength: 22,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MoadianToken",
                table: "Websites",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MoadianLastError",
                table: "VatInvoices",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MoadianReference",
                table: "VatInvoices",
                type: "character varying(100)",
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
                type: "smallint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<int>(
                name: "PartyId",
                table: "JournalEntryLines",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<byte>(
                name: "PartyKind",
                table: "JournalEntryLines",
                type: "smallint",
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
