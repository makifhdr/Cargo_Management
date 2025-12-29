using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Cargo_Management.Migrations
{
    /// <inheritdoc />
    public partial class AddCargoName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CargoName",
                table: "Cargos",
                type: "text",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CargoName",
                table: "Cargos");
        }
    }
}
