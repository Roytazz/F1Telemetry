using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace F1Telemetry.Migrations
{
    /// <inheritdoc />
    public partial class ForeignKeysRequired : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CarId",
                table: "LapTime",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Race_TrackId",
                table: "Race",
                column: "TrackId");

            migrationBuilder.CreateIndex(
                name: "IX_LapTime_CarId",
                table: "LapTime",
                column: "CarId");

            migrationBuilder.CreateIndex(
                name: "IX_LapTime_DriverId",
                table: "LapTime",
                column: "DriverId");

            migrationBuilder.CreateIndex(
                name: "IX_Driver_CarId",
                table: "Driver",
                column: "CarId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Driver_Car_CarId",
                table: "Driver",
                column: "CarId",
                principalTable: "Car",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_LapTime_Car_CarId",
                table: "LapTime",
                column: "CarId",
                principalTable: "Car",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_LapTime_Driver_DriverId",
                table: "LapTime",
                column: "DriverId",
                principalTable: "Driver",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Race_Track_TrackId",
                table: "Race",
                column: "TrackId",
                principalTable: "Track",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Driver_Car_CarId",
                table: "Driver");

            migrationBuilder.DropForeignKey(
                name: "FK_LapTime_Car_CarId",
                table: "LapTime");

            migrationBuilder.DropForeignKey(
                name: "FK_LapTime_Driver_DriverId",
                table: "LapTime");

            migrationBuilder.DropForeignKey(
                name: "FK_Race_Track_TrackId",
                table: "Race");

            migrationBuilder.DropIndex(
                name: "IX_Race_TrackId",
                table: "Race");

            migrationBuilder.DropIndex(
                name: "IX_LapTime_CarId",
                table: "LapTime");

            migrationBuilder.DropIndex(
                name: "IX_LapTime_DriverId",
                table: "LapTime");

            migrationBuilder.DropIndex(
                name: "IX_Driver_CarId",
                table: "Driver");

            migrationBuilder.DropColumn(
                name: "CarId",
                table: "LapTime");
        }
    }
}
