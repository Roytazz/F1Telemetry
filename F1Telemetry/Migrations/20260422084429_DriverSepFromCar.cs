using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace F1Telemetry.Migrations
{
    /// <inheritdoc />
    public partial class DriverSepFromCar : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Driver_Car_CarId",
                table: "Driver");

            migrationBuilder.DropIndex(
                name: "IX_Driver_CarId",
                table: "Driver");

            migrationBuilder.DropColumn(
                name: "CarId",
                table: "Driver");

            migrationBuilder.AddColumn<int>(
                name: "DriverId",
                table: "Car",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Car_DriverId",
                table: "Car",
                column: "DriverId");

            migrationBuilder.AddForeignKey(
                name: "FK_Car_Driver_DriverId",
                table: "Car",
                column: "DriverId",
                principalTable: "Driver",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Car_Driver_DriverId",
                table: "Car");

            migrationBuilder.DropIndex(
                name: "IX_Car_DriverId",
                table: "Car");

            migrationBuilder.DropColumn(
                name: "DriverId",
                table: "Car");

            migrationBuilder.AddColumn<int>(
                name: "CarId",
                table: "Driver",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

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
        }
    }
}
