using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Condo.Modules.Identity.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AlignIdentitySchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_invitations_BuildingId_Email_Role_Status",
                schema: "identity",
                table: "invitations");

            migrationBuilder.DropIndex(
                name: "IX_building_memberships_BuildingId_Email_Role",
                schema: "identity",
                table: "building_memberships");

            migrationBuilder.DropColumn(
                name: "Email",
                schema: "identity",
                table: "building_memberships");

            migrationBuilder.AddColumn<Guid>(
                name: "PropertyUnitId",
                schema: "identity",
                table: "invitations",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<Guid>(
                name: "UserId",
                schema: "identity",
                table: "building_memberships",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateTable(
                name: "unit_assignments",
                schema: "identity",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    PropertyUnitId = table.Column<Guid>(type: "uuid", nullable: false),
                    UserId = table.Column<Guid>(type: "uuid", nullable: false),
                    Role = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_unit_assignments", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_building_memberships_BuildingId_UserId_Role",
                schema: "identity",
                table: "building_memberships",
                columns: new[] { "BuildingId", "UserId", "Role" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_unit_assignments_PropertyUnitId_UserId_Role",
                schema: "identity",
                table: "unit_assignments",
                columns: new[] { "PropertyUnitId", "UserId", "Role" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "unit_assignments",
                schema: "identity");

            migrationBuilder.DropIndex(
                name: "IX_building_memberships_BuildingId_UserId_Role",
                schema: "identity",
                table: "building_memberships");

            migrationBuilder.DropColumn(
                name: "PropertyUnitId",
                schema: "identity",
                table: "invitations");

            migrationBuilder.DropColumn(
                name: "UserId",
                schema: "identity",
                table: "building_memberships");

            migrationBuilder.AddColumn<string>(
                name: "Email",
                schema: "identity",
                table: "building_memberships",
                type: "character varying(256)",
                maxLength: 256,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_invitations_BuildingId_Email_Role_Status",
                schema: "identity",
                table: "invitations",
                columns: new[] { "BuildingId", "Email", "Role", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_building_memberships_BuildingId_Email_Role",
                schema: "identity",
                table: "building_memberships",
                columns: new[] { "BuildingId", "Email", "Role" },
                unique: true);
        }
    }
}
