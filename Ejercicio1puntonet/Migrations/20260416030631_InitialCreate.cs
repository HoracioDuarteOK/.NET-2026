using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Ejercicio1puntonet.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Confederaciones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Confederaciones", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Deportes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Deportes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Paises",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FechaFundacion = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ConfederacionId = table.Column<int>(type: "int", nullable: false),
                    DeporteId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Paises", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Paises_Confederaciones_ConfederacionId",
                        column: x => x.ConfederacionId,
                        principalTable: "Confederaciones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Paises_Deportes_DeporteId",
                        column: x => x.DeporteId,
                        principalTable: "Deportes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Confederaciones",
                columns: new[] { "Id", "Nombre" },
                values: new object[,]
                {
                    { 1, "UEFA" },
                    { 2, "CONMEBOL" },
                    { 3, "CONCACAF" }
                });

            migrationBuilder.InsertData(
                table: "Deportes",
                columns: new[] { "Id", "Nombre" },
                values: new object[,]
                {
                    { 1, "Futbol" },
                    { 2, "Basquet" },
                    { 3, "Rugby" }
                });

            migrationBuilder.InsertData(
                table: "Paises",
                columns: new[] { "Id", "ConfederacionId", "DeporteId", "FechaFundacion", "Nombre" },
                values: new object[,]
                {
                    { 1, 2, 1, new DateTime(1816, 7, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Argentina" },
                    { 2, 1, 1, new DateTime(1479, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Espana" },
                    { 3, 3, 1, new DateTime(1821, 9, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), "Mexico" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Paises_ConfederacionId",
                table: "Paises",
                column: "ConfederacionId");

            migrationBuilder.CreateIndex(
                name: "IX_Paises_DeporteId",
                table: "Paises",
                column: "DeporteId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Paises");

            migrationBuilder.DropTable(
                name: "Confederaciones");

            migrationBuilder.DropTable(
                name: "Deportes");
        }
    }
}
