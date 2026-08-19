using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Auth.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ConvertUserRoleToRolesList : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // "Role" (single int) already has real data for existing users — add "Roles"
            // first, backfill it from "Role" as a 1-element JSON array, then drop "Role".
            migrationBuilder.AddColumn<string>(
                name: "Roles",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "[]");

            migrationBuilder.Sql(
                "UPDATE Users SET Roles = '[' + CAST(Role AS nvarchar(10)) + ']';");

            migrationBuilder.DropColumn(
                name: "Role",
                table: "Users");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "Role",
                table: "Users",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.Sql(@"
                UPDATE u
                SET u.Role = COALESCE((SELECT TOP 1 CAST(value AS int) FROM OPENJSON(u.Roles)), 0)
                FROM Users u;");

            migrationBuilder.DropColumn(
                name: "Roles",
                table: "Users");
        }
    }
}
