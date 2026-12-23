using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace backend.Migrations;

/// <inheritdoc />
public partial class _20261223072042_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "resources",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_resources", x => x.id);
            });

        migrationBuilder.CreateTable(
            name: "users",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                login = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                full_name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                role = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_users", x => x.id);
                table.CheckConstraint("users_role_check", "\"role\" IN ('Reader', 'Librarian', 'Manager')");
            });

        migrationBuilder.CreateTable(
            name: "bookings",
            columns: table => new
            {
                id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                number = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                title = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                resource_id = table.Column<int>(type: "integer", nullable: false),
                status = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValueSql: "NOW()"),
                created_by_user_id = table.Column<int>(type: "integer", nullable: false),
                assignee_user_id = table.Column<int>(type: "integer", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_bookings", x => x.id);
                table.CheckConstraint("bookings_description_check", "char_length(description) BETWEEN 10 AND 500");
                table.CheckConstraint("bookings_status_check", "\"status\" IN ('New', 'InProgress', 'Closed', 'Cancelled')");
                table.CheckConstraint("bookings_title_check", "char_length(title) BETWEEN 5 AND 80");
                table.ForeignKey(
                    name: "FK_bookings_resources_resource_id",
                    column: x => x.resource_id,
                    principalTable: "resources",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_bookings_users_assignee_user_id",
                    column: x => x.assignee_user_id,
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_bookings_users_created_by_user_id",
                    column: x => x.created_by_user_id,
                    principalTable: "users",
                    principalColumn: "id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "bookings_assignee_user_id_idx",
            table: "bookings",
            column: "assignee_user_id");

        migrationBuilder.CreateIndex(
            name: "bookings_resource_id_idx",
            table: "bookings",
            column: "resource_id");

        migrationBuilder.CreateIndex(
            name: "bookings_status_idx",
            table: "bookings",
            column: "status");

        migrationBuilder.CreateIndex(
            name: "IX_bookings_created_by_user_id",
            table: "bookings",
            column: "created_by_user_id");

        migrationBuilder.CreateIndex(
            name: "IX_bookings_number",
            table: "bookings",
            column: "number",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_resources_name",
            table: "resources",
            column: "name",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_users_login",
            table: "users",
            column: "login",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "bookings");

        migrationBuilder.DropTable(
            name: "resources");

        migrationBuilder.DropTable(
            name: "users");
    }
}
