using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace backend.Migrations;

/// <inheritdoc />
public partial class _20261225115148_AddRoleAndStatusLookups : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropCheckConstraint(
            name: "users_role_check",
            table: "users");
        migrationBuilder.DropCheckConstraint(
            name: "bookings_status_check",
            table: "bookings");

        migrationBuilder.CreateTable(
            name: "booking_statuses",
            columns: table => new
            {
                code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_booking_statuses", x => x.code);
            });

        migrationBuilder.CreateTable(
            name: "roles",
            columns: table => new
            {
                code = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_roles", x => x.code);
            });

        migrationBuilder.InsertData(
            table: "booking_statuses",
            columns: new[] { "code", "name" },
            values: new object[,]
            {
                { "Cancelled", "Отменена" },
                { "Closed", "Закрыта" },
                { "InProgress", "В работе" },
                { "New", "Новая" }
            });

        migrationBuilder.InsertData(
            table: "roles",
            columns: new[] { "code", "name" },
            values: new object[,]
            {
                { "Librarian", "Библиотекарь" },
                { "Manager", "Заведующий" },
                { "Reader", "Читатель" }
            });

        migrationBuilder.CreateIndex(
            name: "IX_users_role",
            table: "users",
            column: "role");

        migrationBuilder.AddForeignKey(
            name: "FK_bookings_booking_statuses_status",
            table: "bookings",
            column: "status",
            principalTable: "booking_statuses",
            principalColumn: "code",
            onDelete: ReferentialAction.Restrict);

        migrationBuilder.AddForeignKey(
            name: "FK_users_roles_role",
            table: "users",
            column: "role",
            principalTable: "roles",
            principalColumn: "code",
            onDelete: ReferentialAction.Restrict);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_bookings_booking_statuses_status",
            table: "bookings");

        migrationBuilder.DropForeignKey(
            name: "FK_users_roles_role",
            table: "users");

        migrationBuilder.DropTable(
            name: "booking_statuses");

        migrationBuilder.DropTable(
            name: "roles");

        migrationBuilder.DropIndex(
            name: "IX_users_role",
            table: "users");

        migrationBuilder.AddCheckConstraint(
            name: "users_role_check",
            table: "users",
            sql: "\"role\" IN ('Reader', 'Librarian', 'Manager')");

        migrationBuilder.AddCheckConstraint(
            name: "bookings_status_check",
            table: "bookings",
            sql: "\"status\" IN ('New', 'InProgress', 'Closed', 'Cancelled')");
    }
}
