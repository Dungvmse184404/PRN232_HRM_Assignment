using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HRM.Assignment.Racing.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddIsActiveToTracks : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "is_active",
                table: "tracks",
                type: "boolean",
                nullable: false,
                defaultValue: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "is_active",
                table: "tracks");
        }
    }
}
