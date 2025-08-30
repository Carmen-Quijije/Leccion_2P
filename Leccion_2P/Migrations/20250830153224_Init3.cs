using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Leccion_CarmenQuijije.Migrations
{
    /// <inheritdoc />
    public partial class Init3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ESTADO",
                table: "EMPLEADO");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "ESTADO",
                table: "EMPLEADO",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
