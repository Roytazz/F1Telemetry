using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace F1Telemetry.Migrations
{
    /// <inheritdoc />
    public partial class FixDriverIdName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Car_Driver_DriverId",
                table: "Car");

            migrationBuilder.DropColumn(
                name: "DrivedId",
                table: "Car");

            migrationBuilder.AlterColumn<int>(
                name: "DriverId",
                table: "Car",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "INTEGER",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Car_Driver_DriverId",
                table: "Car",
                column: "DriverId",
                principalTable: "Driver",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Car_Driver_DriverId",
                table: "Car");

            migrationBuilder.AlterColumn<int>(
                name: "DriverId",
                table: "Car",
                type: "INTEGER",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.AddColumn<int>(
                name: "DrivedId",
                table: "Car",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddForeignKey(
                name: "FK_Car_Driver_DriverId",
                table: "Car",
                column: "DriverId",
                principalTable: "Driver",
                principalColumn: "Id");
        }
    }
}
