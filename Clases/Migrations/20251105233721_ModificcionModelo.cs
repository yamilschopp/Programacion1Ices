using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Clases.Migrations
{
    /// <inheritdoc />
    public partial class ModificcionModelo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Apellido",
                table: "Clientes",
                newName: "Dni");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Dni",
                table: "Clientes",
                newName: "Apellido");
        }
    }
}
