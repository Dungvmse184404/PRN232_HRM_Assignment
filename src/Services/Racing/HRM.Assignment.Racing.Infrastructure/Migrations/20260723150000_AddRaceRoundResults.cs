using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HRM.Assignment.Racing.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddRaceRoundResults : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "race_round_results",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    round_id = table.Column<Guid>(type: "uuid", nullable: false),
                    race_entry_id = table.Column<Guid>(type: "uuid", nullable: false),
                    horse_id = table.Column<Guid>(type: "uuid", nullable: false),
                    jockey_id = table.Column<Guid>(type: "uuid", nullable: true),
                    finish_position = table.Column<int>(type: "integer", nullable: false),
                    points = table.Column<int>(type: "integer", nullable: false),
                    recorded_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_race_round_results", x => x.id);
                    table.ForeignKey(
                        name: "FK_race_round_results_race_rounds_round_id",
                        column: x => x.round_id,
                        principalTable: "race_rounds",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_race_round_results_race_entries_race_entry_id",
                        column: x => x.race_entry_id,
                        principalTable: "race_entries",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_race_round_results_jockeys_jockey_id",
                        column: x => x.jockey_id,
                        principalTable: "jockeys",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ux_race_round_results_round_entry",
                table: "race_round_results",
                columns: new[] { "round_id", "race_entry_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_race_round_results_race_entry_id",
                table: "race_round_results",
                column: "race_entry_id");

            migrationBuilder.CreateIndex(
                name: "IX_race_round_results_jockey_id",
                table: "race_round_results",
                column: "jockey_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "race_round_results");
        }
    }
}
