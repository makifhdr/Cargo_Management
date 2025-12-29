using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cargo_Management.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cargos_Vehicles_VehicleId",
                table: "Cargos");

            migrationBuilder.DropIndex(
                name: "IX_Cargos_VehicleId",
                table: "Cargos");

            migrationBuilder.DropColumn(
                name: "VehicleId",
                table: "Cargos");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "VehicleId",
                table: "Cargos",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Cargos_VehicleId",
                table: "Cargos",
                column: "VehicleId");

            migrationBuilder.AddForeignKey(
                name: "FK_Cargos_Vehicles_VehicleId",
                table: "Cargos",
                column: "VehicleId",
                principalTable: "Vehicles",
                principalColumn: "Id");
        }
    }
}
