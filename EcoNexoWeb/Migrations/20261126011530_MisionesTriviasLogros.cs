using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EcoNexoWeb.Migrations
{
    /// <inheritdoc />
    public partial class MisionesTriviasLogros : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Desafios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExpedicionId = table.Column<int>(type: "int", nullable: false),
                    Escenario = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Explicacion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EsRetoDiario = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Desafios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Desafios_Expediciones_ExpedicionId",
                        column: x => x.ExpedicionId,
                        principalTable: "Expediciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Logros",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Icono = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Condicion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Valor = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Logros", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PreguntasTrivia",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ExpedicionId = table.Column<int>(type: "int", nullable: false),
                    Enunciado = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OpcionA = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OpcionB = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OpcionC = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    OpcionD = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RespuestaCorrecta = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Explicacion = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PreguntasTrivia", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PreguntasTrivia_Expediciones_ExpedicionId",
                        column: x => x.ExpedicionId,
                        principalTable: "Expediciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OpcionesDesafio",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DesafioId = table.Column<int>(type: "int", nullable: false),
                    Texto = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ImpactoSalud = table.Column<int>(type: "int", nullable: false),
                    EsCorrecta = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OpcionesDesafio", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OpcionesDesafio_Desafios_DesafioId",
                        column: x => x.DesafioId,
                        principalTable: "Desafios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Desafios_ExpedicionId",
                table: "Desafios",
                column: "ExpedicionId");

            migrationBuilder.CreateIndex(
                name: "IX_OpcionesDesafio_DesafioId",
                table: "OpcionesDesafio",
                column: "DesafioId");

            migrationBuilder.CreateIndex(
                name: "IX_PreguntasTrivia_ExpedicionId",
                table: "PreguntasTrivia",
                column: "ExpedicionId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Logros");

            migrationBuilder.DropTable(
                name: "OpcionesDesafio");

            migrationBuilder.DropTable(
                name: "PreguntasTrivia");

            migrationBuilder.DropTable(
                name: "Desafios");
        }
    }
}
