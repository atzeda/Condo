using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Condo.Modules.ExpenseAllocation.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialExpenseAllocationSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "expense_allocation");

            migrationBuilder.CreateTable(
                name: "expense_allocations",
                schema: "expense_allocation",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    ExpenseId = table.Column<Guid>(type: "uuid", nullable: false),
                    UnitId = table.Column<Guid>(type: "uuid", nullable: false),
                    UnitNumber = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    OwnershipShareSnapshot = table.Column<decimal>(type: "numeric(18,4)", precision: 18, scale: 4, nullable: false),
                    AllocatedAmount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_expense_allocations", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "expenses",
                schema: "expense_allocation",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    BuildingId = table.Column<Guid>(type: "uuid", nullable: false),
                    Title = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    Amount = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    Category = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_expenses", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_expense_allocations_ExpenseId",
                schema: "expense_allocation",
                table: "expense_allocations",
                column: "ExpenseId");

            migrationBuilder.CreateIndex(
                name: "IX_expense_allocations_UnitId",
                schema: "expense_allocation",
                table: "expense_allocations",
                column: "UnitId");

            migrationBuilder.CreateIndex(
                name: "IX_expenses_BuildingId",
                schema: "expense_allocation",
                table: "expenses",
                column: "BuildingId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "expense_allocations",
                schema: "expense_allocation");

            migrationBuilder.DropTable(
                name: "expenses",
                schema: "expense_allocation");
        }
    }
}
