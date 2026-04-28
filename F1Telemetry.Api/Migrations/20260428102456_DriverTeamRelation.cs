using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace F1Telemetry.Api.Migrations
{
    /// <inheritdoc />
    public partial class DriverTeamRelation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Driver_Team_TeamId",
                table: "Driver");

            migrationBuilder.AlterColumn<int>(
                name: "TeamId",
                table: "Driver",
                type: "INTEGER",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "INTEGER");

            migrationBuilder.AddForeignKey(
                name: "FK_Driver_Team_TeamId",
                table: "Driver",
                column: "TeamId",
                principalTable: "Team",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Driver_Team_TeamId",
                table: "Driver");

            migrationBuilder.AlterColumn<int>(
                name: "TeamId",
                table: "Driver",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "INTEGER",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Driver_Team_TeamId",
                table: "Driver",
                column: "TeamId",
                principalTable: "Team",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
