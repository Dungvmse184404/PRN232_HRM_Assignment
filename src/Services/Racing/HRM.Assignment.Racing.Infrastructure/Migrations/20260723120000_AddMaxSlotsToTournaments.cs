using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HRM.Assignment.Racing.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddMaxSlotsToTournaments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "max_slots",
                table: "tournaments",
                type: "integer",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "max_slots",
                table: "tournaments");
        }
    }
}
