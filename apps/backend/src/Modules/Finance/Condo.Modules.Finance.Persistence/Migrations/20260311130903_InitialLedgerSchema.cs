using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Condo.Modules.Finance.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialLedgerSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "ledger");

            migrationBuilder.CreateTable(
                name: "ledger_entries",
                schema: "ledger",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    BuildingId = table.Column<Guid>(type: "uuid", nullable: false),
                    UnitId = table.Column<Guid>(type: "uuid", nullable: true),
                    LiabilityId = table.Column<Guid>(type: "uuid", nullable: true),
                    PaymentId = table.Column<Guid>(type: "uuid", nullable: true),
                    Type = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    Description = table.Column<string>(type: "character varying(400)", maxLength: 400, nullable: false),
                    Amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ledger_entries", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "liabilities",
                schema: "ledger",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    BuildingId = table.Column<Guid>(type: "uuid", nullable: false),
                    ExpenseId = table.Column<Guid>(type: "uuid", nullable: false),
                    UnitId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: true),
                    ChargeTarget = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    UnitNumber = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    OriginalAmount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    RemainingAmount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Status = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    DueDateUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_liabilities", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "payment_transactions",
                schema: "ledger",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    BuildingId = table.Column<Guid>(type: "uuid", nullable: false),
                    UnitId = table.Column<Guid>(type: "uuid", nullable: false),
                    Amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Note = table.Column<string>(type: "character varying(400)", maxLength: 400, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_payment_transactions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "reserve_fund_transactions",
                schema: "ledger",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    BuildingId = table.Column<Guid>(type: "uuid", nullable: false),
                    Type = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    Amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Note = table.Column<string>(type: "character varying(400)", maxLength: 400, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_reserve_fund_transactions", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ledger_entries_BuildingId",
                schema: "ledger",
                table: "ledger_entries",
                column: "BuildingId");

            migrationBuilder.CreateIndex(
                name: "IX_ledger_entries_LiabilityId",
                schema: "ledger",
                table: "ledger_entries",
                column: "LiabilityId");

            migrationBuilder.CreateIndex(
                name: "IX_ledger_entries_PaymentId",
                schema: "ledger",
                table: "ledger_entries",
                column: "PaymentId");

            migrationBuilder.CreateIndex(
                name: "IX_ledger_entries_UnitId",
                schema: "ledger",
                table: "ledger_entries",
                column: "UnitId");

            migrationBuilder.CreateIndex(
                name: "IX_liabilities_BuildingId",
                schema: "ledger",
                table: "liabilities",
                column: "BuildingId");

            migrationBuilder.CreateIndex(
                name: "IX_liabilities_ExpenseId",
                schema: "ledger",
                table: "liabilities",
                column: "ExpenseId");

            migrationBuilder.CreateIndex(
                name: "IX_liabilities_UnitId",
                schema: "ledger",
                table: "liabilities",
                column: "UnitId");

            migrationBuilder.CreateIndex(
                name: "IX_payment_transactions_BuildingId",
                schema: "ledger",
                table: "payment_transactions",
                column: "BuildingId");

            migrationBuilder.CreateIndex(
                name: "IX_payment_transactions_UnitId",
                schema: "ledger",
                table: "payment_transactions",
                column: "UnitId");

            migrationBuilder.CreateIndex(
                name: "IX_reserve_fund_transactions_BuildingId",
                schema: "ledger",
                table: "reserve_fund_transactions",
                column: "BuildingId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ledger_entries",
                schema: "ledger");

            migrationBuilder.DropTable(
                name: "liabilities",
                schema: "ledger");

            migrationBuilder.DropTable(
                name: "payment_transactions",
                schema: "ledger");

            migrationBuilder.DropTable(
                name: "reserve_fund_transactions",
                schema: "ledger");
        }
    }
}
