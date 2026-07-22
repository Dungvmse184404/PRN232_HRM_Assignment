using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HRM.Assignment.Racing.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddIsActiveToTournamentAndRace : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "is_active",
                table: "tournaments",
                type: "boolean",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddColumn<bool>(
                name: "is_active",
                table: "races",
                type: "boolean",
                nullable: false,
                defaultValue: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "is_active",
                table: "tournaments");

            migrationBuilder.DropColumn(
                name: "is_active",
                table: "races");
        }
    }
}
