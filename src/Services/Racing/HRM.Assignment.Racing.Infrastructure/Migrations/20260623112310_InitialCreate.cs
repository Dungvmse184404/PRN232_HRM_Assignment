using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HRM.Assignment.Racing.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "jockeys",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    full_name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    license_no = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    experience_years = table.Column<int>(type: "integer", nullable: true),
                    weight_kg = table.Column<decimal>(type: "numeric(5,2)", precision: 5, scale: 2, nullable: true),
                    status = table.Column<short>(type: "smallint", nullable: false),
                    total_races = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    total_wins = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_jockeys", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "tournaments",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    location = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    start_date = table.Column<DateOnly>(type: "date", nullable: false),
                    end_date = table.Column<DateOnly>(type: "date", nullable: false),
                    status = table.Column<short>(type: "smallint", nullable: false),
                    total_prize_pool = table.Column<decimal>(type: "numeric(14,2)", precision: 14, scale: 2, nullable: true),
                    created_by = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tournaments", x => x.id);
                    table.CheckConstraint("ck_tournaments_dates", "end_date >= start_date");
                });

            migrationBuilder.CreateTable(
                name: "tracks",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    length_m = table.Column<int>(type: "integer", nullable: false),
                    surface_type = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    location = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tracks", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "tournament_standings",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tournament_id = table.Column<Guid>(type: "uuid", nullable: false),
                    horse_id = table.Column<Guid>(type: "uuid", nullable: true),
                    jockey_id = table.Column<Guid>(type: "uuid", nullable: true),
                    points = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    wins = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    rank = table.Column<int>(type: "integer", nullable: true),
                    updated_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tournament_standings", x => x.id);
                    table.ForeignKey(
                        name: "FK_tournament_standings_tournaments_tournament_id",
                        column: x => x.tournament_id,
                        principalTable: "tournaments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "races",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tournament_id = table.Column<Guid>(type: "uuid", nullable: false),
                    track_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    scheduled_start = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    scheduled_end = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    distance_m = table.Column<int>(type: "integer", nullable: false),
                    max_horses = table.Column<int>(type: "integer", nullable: false),
                    registration_deadline = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    status = table.Column<short>(type: "smallint", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_races", x => x.id);
                    table.ForeignKey(
                        name: "FK_races_tournaments_tournament_id",
                        column: x => x.tournament_id,
                        principalTable: "tournaments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_races_tracks_track_id",
                        column: x => x.track_id,
                        principalTable: "tracks",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "jockey_invitations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    race_id = table.Column<Guid>(type: "uuid", nullable: false),
                    horse_id = table.Column<Guid>(type: "uuid", nullable: false),
                    owner_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    jockey_id = table.Column<Guid>(type: "uuid", nullable: false),
                    status = table.Column<short>(type: "smallint", nullable: false),
                    message = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    invited_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    responded_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_jockey_invitations", x => x.id);
                    table.ForeignKey(
                        name: "FK_jockey_invitations_jockeys_jockey_id",
                        column: x => x.jockey_id,
                        principalTable: "jockeys",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_jockey_invitations_races_race_id",
                        column: x => x.race_id,
                        principalTable: "races",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "race_entries",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    race_id = table.Column<Guid>(type: "uuid", nullable: false),
                    horse_id = table.Column<Guid>(type: "uuid", nullable: false),
                    owner_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    jockey_id = table.Column<Guid>(type: "uuid", nullable: true),
                    lane_no = table.Column<int>(type: "integer", nullable: true),
                    status = table.Column<short>(type: "smallint", nullable: false),
                    registered_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    confirmed_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_race_entries", x => x.id);
                    table.ForeignKey(
                        name: "FK_race_entries_jockeys_jockey_id",
                        column: x => x.jockey_id,
                        principalTable: "jockeys",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_race_entries_races_race_id",
                        column: x => x.race_id,
                        principalTable: "races",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "race_reports",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    race_id = table.Column<Guid>(type: "uuid", nullable: false),
                    referee_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    summary = table.Column<string>(type: "text", nullable: true),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_race_reports", x => x.id);
                    table.ForeignKey(
                        name: "FK_race_reports_races_race_id",
                        column: x => x.race_id,
                        principalTable: "races",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "race_rounds",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    race_id = table.Column<Guid>(type: "uuid", nullable: false),
                    round_number = table.Column<int>(type: "integer", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    scheduled_time = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    status = table.Column<short>(type: "smallint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_race_rounds", x => x.id);
                    table.ForeignKey(
                        name: "FK_race_rounds_races_race_id",
                        column: x => x.race_id,
                        principalTable: "races",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "referee_assignments",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    race_id = table.Column<Guid>(type: "uuid", nullable: false),
                    referee_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    assigned_by = table.Column<Guid>(type: "uuid", nullable: false),
                    status = table.Column<short>(type: "smallint", nullable: false),
                    assigned_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_referee_assignments", x => x.id);
                    table.ForeignKey(
                        name: "FK_referee_assignments_races_race_id",
                        column: x => x.race_id,
                        principalTable: "races",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "horse_inspections",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    race_entry_id = table.Column<Guid>(type: "uuid", nullable: false),
                    referee_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    result = table.Column<short>(type: "smallint", nullable: false),
                    note = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    inspected_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_horse_inspections", x => x.id);
                    table.ForeignKey(
                        name: "FK_horse_inspections_race_entries_race_entry_id",
                        column: x => x.race_entry_id,
                        principalTable: "race_entries",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "prizes",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    tournament_id = table.Column<Guid>(type: "uuid", nullable: true),
                    race_id = table.Column<Guid>(type: "uuid", nullable: true),
                    race_entry_id = table.Column<Guid>(type: "uuid", nullable: true),
                    horse_id = table.Column<Guid>(type: "uuid", nullable: false),
                    owner_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    rank = table.Column<int>(type: "integer", nullable: false),
                    amount = table.Column<decimal>(type: "numeric(14,2)", precision: 14, scale: 2, nullable: false),
                    currency = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, defaultValue: "VND"),
                    status = table.Column<short>(type: "smallint", nullable: false),
                    awarded_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_prizes", x => x.id);
                    table.ForeignKey(
                        name: "FK_prizes_race_entries_race_entry_id",
                        column: x => x.race_entry_id,
                        principalTable: "race_entries",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_prizes_races_race_id",
                        column: x => x.race_id,
                        principalTable: "races",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_prizes_tournaments_tournament_id",
                        column: x => x.tournament_id,
                        principalTable: "tournaments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "race_results",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    race_id = table.Column<Guid>(type: "uuid", nullable: false),
                    race_entry_id = table.Column<Guid>(type: "uuid", nullable: false),
                    horse_id = table.Column<Guid>(type: "uuid", nullable: false),
                    jockey_id = table.Column<Guid>(type: "uuid", nullable: true),
                    finish_position = table.Column<int>(type: "integer", nullable: true),
                    finish_time_ms = table.Column<int>(type: "integer", nullable: true),
                    status = table.Column<short>(type: "smallint", nullable: false),
                    confirmed_by = table.Column<Guid>(type: "uuid", nullable: true),
                    confirmed_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    published_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_race_results", x => x.id);
                    table.ForeignKey(
                        name: "FK_race_results_jockeys_jockey_id",
                        column: x => x.jockey_id,
                        principalTable: "jockeys",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_race_results_race_entries_race_entry_id",
                        column: x => x.race_entry_id,
                        principalTable: "race_entries",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_race_results_races_race_id",
                        column: x => x.race_id,
                        principalTable: "races",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "violations",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    race_id = table.Column<Guid>(type: "uuid", nullable: false),
                    race_entry_id = table.Column<Guid>(type: "uuid", nullable: true),
                    jockey_id = table.Column<Guid>(type: "uuid", nullable: true),
                    type = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    severity = table.Column<short>(type: "smallint", nullable: false),
                    penalty = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: true),
                    note = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    recorded_by = table.Column<Guid>(type: "uuid", nullable: false),
                    recorded_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_violations", x => x.id);
                    table.ForeignKey(
                        name: "FK_violations_jockeys_jockey_id",
                        column: x => x.jockey_id,
                        principalTable: "jockeys",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_violations_race_entries_race_entry_id",
                        column: x => x.race_entry_id,
                        principalTable: "race_entries",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_violations_races_race_id",
                        column: x => x.race_id,
                        principalTable: "races",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_horse_inspections_race_entry_id",
                table: "horse_inspections",
                column: "race_entry_id");

            migrationBuilder.CreateIndex(
                name: "IX_jockey_invitations_jockey_id",
                table: "jockey_invitations",
                column: "jockey_id");

            migrationBuilder.CreateIndex(
                name: "ix_jockey_invitations_race_id",
                table: "jockey_invitations",
                column: "race_id");

            migrationBuilder.CreateIndex(
                name: "ux_jockeys_user_id",
                table: "jockeys",
                column: "user_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_prizes_race_entry_id",
                table: "prizes",
                column: "race_entry_id");

            migrationBuilder.CreateIndex(
                name: "IX_prizes_race_id",
                table: "prizes",
                column: "race_id");

            migrationBuilder.CreateIndex(
                name: "IX_prizes_tournament_id",
                table: "prizes",
                column: "tournament_id");

            migrationBuilder.CreateIndex(
                name: "ix_race_entries_horse_id",
                table: "race_entries",
                column: "horse_id");

            migrationBuilder.CreateIndex(
                name: "IX_race_entries_jockey_id",
                table: "race_entries",
                column: "jockey_id");

            migrationBuilder.CreateIndex(
                name: "ux_race_entries_race_horse",
                table: "race_entries",
                columns: new[] { "race_id", "horse_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_race_reports_race_id",
                table: "race_reports",
                column: "race_id");

            migrationBuilder.CreateIndex(
                name: "IX_race_results_jockey_id",
                table: "race_results",
                column: "jockey_id");

            migrationBuilder.CreateIndex(
                name: "IX_race_results_race_entry_id",
                table: "race_results",
                column: "race_entry_id");

            migrationBuilder.CreateIndex(
                name: "ux_race_results_race_entry",
                table: "race_results",
                columns: new[] { "race_id", "race_entry_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_race_rounds_race_round",
                table: "race_rounds",
                columns: new[] { "race_id", "round_number" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_races_tournament_id",
                table: "races",
                column: "tournament_id");

            migrationBuilder.CreateIndex(
                name: "ix_races_track_id",
                table: "races",
                column: "track_id");

            migrationBuilder.CreateIndex(
                name: "ux_referee_assignments_race_referee",
                table: "referee_assignments",
                columns: new[] { "race_id", "referee_user_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_tournament_standings_tournament_id",
                table: "tournament_standings",
                column: "tournament_id");

            migrationBuilder.CreateIndex(
                name: "IX_violations_jockey_id",
                table: "violations",
                column: "jockey_id");

            migrationBuilder.CreateIndex(
                name: "IX_violations_race_entry_id",
                table: "violations",
                column: "race_entry_id");

            migrationBuilder.CreateIndex(
                name: "ix_violations_race_id",
                table: "violations",
                column: "race_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "horse_inspections");

            migrationBuilder.DropTable(
                name: "jockey_invitations");

            migrationBuilder.DropTable(
                name: "prizes");

            migrationBuilder.DropTable(
                name: "race_reports");

            migrationBuilder.DropTable(
                name: "race_results");

            migrationBuilder.DropTable(
                name: "race_rounds");

            migrationBuilder.DropTable(
                name: "referee_assignments");

            migrationBuilder.DropTable(
                name: "tournament_standings");

            migrationBuilder.DropTable(
                name: "violations");

            migrationBuilder.DropTable(
                name: "race_entries");

            migrationBuilder.DropTable(
                name: "jockeys");

            migrationBuilder.DropTable(
                name: "races");

            migrationBuilder.DropTable(
                name: "tournaments");

            migrationBuilder.DropTable(
                name: "tracks");
        }
    }
}
