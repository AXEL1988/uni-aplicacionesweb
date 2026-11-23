using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace FutbolWeb.Migrations
{
    /// <inheritdoc />
    public partial class CrearTablas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "arbitros",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    cedula = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    telefono = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    anios_experiencia = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_arbitros", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "campeonatos",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    sede = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    fecha_inicio = table.Column<DateOnly>(type: "date", nullable: false),
                    fecha_fin = table.Column<DateOnly>(type: "date", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_campeonatos", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "categorias",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    edad_minima = table.Column<int>(type: "integer", nullable: false),
                    edad_maxima = table.Column<int>(type: "integer", nullable: false),
                    campeonato_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_categorias", x => x.id);
                    table.ForeignKey(
                        name: "FK_categorias_campeonatos_campeonato_id",
                        column: x => x.campeonato_id,
                        principalTable: "campeonatos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "jugadores",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    posicion = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    fecha_nacimiento = table.Column<DateOnly>(type: "date", nullable: false),
                    categoria_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_jugadores", x => x.id);
                    table.ForeignKey(
                        name: "FK_jugadores_categorias_categoria_id",
                        column: x => x.categoria_id,
                        principalTable: "categorias",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "resultados",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    fecha_partido = table.Column<DateOnly>(type: "date", nullable: false),
                    goles = table.Column<int>(type: "integer", nullable: false),
                    jugador_id = table.Column<int>(type: "integer", nullable: false),
                    arbitro_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_resultados", x => x.id);
                    table.ForeignKey(
                        name: "FK_resultados_arbitros_arbitro_id",
                        column: x => x.arbitro_id,
                        principalTable: "arbitros",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_resultados_jugadores_jugador_id",
                        column: x => x.jugador_id,
                        principalTable: "jugadores",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "arbitros",
                columns: new[] { "id", "anios_experiencia", "cedula", "nombre", "telefono" },
                values: new object[,]
                {
                    { 1, 8, "1803456789", "Luis Quiroz", "0991112233" },
                    { 2, 3, "1712345678", "Jorge Almeida", "0984445566" }
                });

            migrationBuilder.InsertData(
                table: "campeonatos",
                columns: new[] { "id", "fecha_fin", "fecha_inicio", "nombre", "sede" },
                values: new object[,]
                {
                    { 1, new DateOnly(2026, 12, 12), new DateOnly(2026, 9, 5), "Copa Uniandes 2026", "Ambato" },
                    { 2, new DateOnly(2027, 1, 30), new DateOnly(2026, 10, 3), "Torneo Interbarrial", "Quito" }
                });

            migrationBuilder.InsertData(
                table: "categorias",
                columns: new[] { "id", "campeonato_id", "edad_maxima", "edad_minima", "nombre" },
                values: new object[,]
                {
                    { 1, 1, 18, 15, "Sub-18" },
                    { 2, 1, 35, 18, "Libre" },
                    { 3, 2, 55, 36, "Máster" }
                });

            migrationBuilder.InsertData(
                table: "jugadores",
                columns: new[] { "id", "categoria_id", "fecha_nacimiento", "nombre", "posicion" },
                values: new object[,]
                {
                    { 1, 1, new DateOnly(2009, 4, 18), "Kevin Paredes", "Delantero" },
                    { 2, 2, new DateOnly(2001, 8, 2), "Andrés Villacís", "Mediocampista" },
                    { 3, 3, new DateOnly(1985, 1, 27), "Marco Toapanta", "Defensa" }
                });

            migrationBuilder.InsertData(
                table: "resultados",
                columns: new[] { "id", "arbitro_id", "fecha_partido", "goles", "jugador_id" },
                values: new object[,]
                {
                    { 1, 1, new DateOnly(2026, 9, 12), 2, 1 },
                    { 2, 2, new DateOnly(2026, 9, 19), 1, 2 },
                    { 3, 1, new DateOnly(2026, 10, 10), 0, 3 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_categorias_campeonato_id",
                table: "categorias",
                column: "campeonato_id");

            migrationBuilder.CreateIndex(
                name: "IX_jugadores_categoria_id",
                table: "jugadores",
                column: "categoria_id");

            migrationBuilder.CreateIndex(
                name: "IX_resultados_arbitro_id",
                table: "resultados",
                column: "arbitro_id");

            migrationBuilder.CreateIndex(
                name: "IX_resultados_jugador_id",
                table: "resultados",
                column: "jugador_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "resultados");

            migrationBuilder.DropTable(
                name: "arbitros");

            migrationBuilder.DropTable(
                name: "jugadores");

            migrationBuilder.DropTable(
                name: "categorias");

            migrationBuilder.DropTable(
                name: "campeonatos");
        }
    }
}
