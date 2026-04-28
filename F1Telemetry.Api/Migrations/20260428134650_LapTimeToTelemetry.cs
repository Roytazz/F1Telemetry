using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace F1Telemetry.Api.Migrations
{
    /// <inheritdoc />
    public partial class LapTimeToTelemetry : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LapTime");

            migrationBuilder.CreateTable(
                name: "LapTelemetry",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    DriverId = table.Column<int>(type: "INTEGER", nullable: false),
                    RaceId = table.Column<int>(type: "INTEGER", nullable: false),
                    Lap = table.Column<int>(type: "INTEGER", nullable: false),
                    Pitstop = table.Column<bool>(type: "INTEGER", nullable: false),
                    Sector1Time = table.Column<double>(type: "REAL", nullable: false),
                    Sector2Time = table.Column<double>(type: "REAL", nullable: false),
                    Sector3Time = table.Column<double>(type: "REAL", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LapTelemetry", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LapTelemetry_Driver_DriverId",
                        column: x => x.DriverId,
                        principalTable: "Driver",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_LapTelemetry_Race_RaceId",
                        column: x => x.RaceId,
                        principalTable: "Race",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LapTelemetry_DriverId",
                table: "LapTelemetry",
                column: "DriverId");

            migrationBuilder.CreateIndex(
                name: "IX_LapTelemetry_RaceId",
                table: "LapTelemetry",
                column: "RaceId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "LapTelemetry");

            migrationBuilder.CreateTable(
                name: "LapTime",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    DriverId = table.Column<int>(type: "INTEGER", nullable: false),
                    Sector1Time = table.Column<double>(type: "REAL", nullable: false),
                    Sector2Time = table.Column<double>(type: "REAL", nullable: false),
                    Sector3Time = table.Column<double>(type: "REAL", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LapTime", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LapTime_Driver_DriverId",
                        column: x => x.DriverId,
                        principalTable: "Driver",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_LapTime_DriverId",
                table: "LapTime",
                column: "DriverId");
        }
    }
}
