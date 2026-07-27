using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HRM.Assignment.Prediction.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddRaceForecast : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "race_forecasts",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    race_id = table.Column<Guid>(type: "uuid", nullable: false),
                    model = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    prompt_version = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    status = table.Column<short>(type: "smallint", nullable: false),
                    generated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    expires_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    raw_response = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_race_forecasts", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "race_forecast_horses",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    race_forecast_id = table.Column<Guid>(type: "uuid", nullable: false),
                    horse_id = table.Column<Guid>(type: "uuid", nullable: false),
                    win_probability = table.Column<decimal>(type: "numeric(6,4)", precision: 6, scale: 4, nullable: false),
                    reasoning = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    suggested_odds = table.Column<decimal>(type: "numeric(10,2)", precision: 10, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_race_forecast_horses", x => x.id);
                    table.ForeignKey(
                        name: "FK_race_forecast_horses_race_forecasts_race_forecast_id",
                        column: x => x.race_forecast_id,
                        principalTable: "race_forecasts",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_race_forecast_horses_forecast_id",
                table: "race_forecast_horses",
                column: "race_forecast_id");

            migrationBuilder.CreateIndex(
                name: "ix_race_forecasts_race_id",
                table: "race_forecasts",
                column: "race_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "race_forecast_horses");

            migrationBuilder.DropTable(
                name: "race_forecasts");
        }
    }
}
