using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cargo_Management.Migrations
{
    /// <inheritdoc />
    public partial class StationIdColumnName2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Cargos_StationId",
                table: "Cargos",
                column: "StationId");

            migrationBuilder.AddForeignKey(
                name: "FK_Cargos_Stations_StationId",
                table: "Cargos",
                column: "StationId",
                principalTable: "Stations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cargos_Stations_StationId",
                table: "Cargos");

            migrationBuilder.DropIndex(
                name: "IX_Cargos_StationId",
                table: "Cargos");
        }
    }
}
