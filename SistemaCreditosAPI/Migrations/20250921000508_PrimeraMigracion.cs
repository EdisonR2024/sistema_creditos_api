using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SistemaCreditosAPI.Migrations
{
    /// <inheritdoc />
    public partial class PrimeraMigracion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TipoCredito",
                columns: table => new
                {
                    Codigo = table.Column<string>(type: "varchar(15)", nullable: false),
                    Nombre = table.Column<string>(type: "varchar(60)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoCredito", x => x.Codigo);
                });

            migrationBuilder.CreateTable(
                name: "Operaciones",
                columns: table => new
                {
                    OperacionID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Identificacion = table.Column<string>(type: "varchar(10)", nullable: false),
                    Nombre = table.Column<string>(type: "varchar(100)", nullable: false),
                    TipoCredito = table.Column<string>(type: "varchar(15)", nullable: false),
                    Monto = table.Column<decimal>(type: "money", nullable: false),
                    FechaInicio = table.Column<DateTime>(type: "date", nullable: false),
                    PlazoMeses = table.Column<int>(type: "int", nullable: false),
                    Aprobado = table.Column<bool>(type: "bit", nullable: false),
                    FechaRegistro = table.Column<DateTime>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Operaciones", x => x.OperacionID);
                    table.ForeignKey(
                        name: "FK_Operaciones_TipoCredito_TipoCredito",
                        column: x => x.TipoCredito,
                        principalTable: "TipoCredito",
                        principalColumn: "Codigo",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Operaciones_TipoCredito",
                table: "Operaciones",
                column: "TipoCredito");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Operaciones");

            migrationBuilder.DropTable(
                name: "TipoCredito");
        }
    }
}
