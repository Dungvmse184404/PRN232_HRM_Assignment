using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HRM.Assignment.Racing.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddIsActiveToRacing : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "is_active",
                table: "race_results",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "is_active",
                table: "race_entries",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "is_active",
                table: "jockey_invitations",
                type: "boolean",
                nullable: false,
                defaultValue: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "is_active",
                table: "race_results");

            migrationBuilder.DropColumn(
                name: "is_active",
                table: "race_entries");

            migrationBuilder.DropColumn(
                name: "is_active",
                table: "jockey_invitations");
        }
    }
}
