using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HRM.Assignment.Racing.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddPublishResultsUniqueConstraints : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_prizes_race_id",
                table: "prizes");

            migrationBuilder.CreateIndex(
                name: "ux_tournament_standings_tournament_horse",
                table: "tournament_standings",
                columns: new[] { "tournament_id", "horse_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_prizes_race_rank",
                table: "prizes",
                columns: new[] { "race_id", "rank" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "ux_tournament_standings_tournament_horse",
                table: "tournament_standings");

            migrationBuilder.DropIndex(
                name: "ux_prizes_race_rank",
                table: "prizes");

            migrationBuilder.CreateIndex(
                name: "IX_prizes_race_id",
                table: "prizes",
                column: "race_id");
        }
    }
}
