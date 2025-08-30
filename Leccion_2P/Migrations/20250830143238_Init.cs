using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Leccion_CarmenQuijije.Migrations
{
    /// <inheritdoc />
    public partial class Init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EMPLEADO",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NOMBRE = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    APELLIDO = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CARGO = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SALARIO = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    FECHA_INGRESO = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ANTIGUEDAD = table.Column<int>(type: "int", nullable: false),
                    ESTADO = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EMPLEADO", x => x.ID);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EMPLEADO");
        }
    }
}
