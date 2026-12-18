using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MusicaWeb.Migrations
{
    /// <inheritdoc />
    public partial class CrearTablas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "albumes",
                columns: table => new
                {
                    album_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    titulo = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    genero = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    año_lanzamiento = table.Column<int>(type: "integer", nullable: false),
                    discografica = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_albumes", x => x.album_id);
                });

            migrationBuilder.CreateTable(
                name: "artistas",
                columns: table => new
                {
                    artista_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    apellido = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    fecha_nacimiento = table.Column<DateOnly>(type: "date", nullable: false),
                    nacionalidad = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_artistas", x => x.artista_id);
                });

            migrationBuilder.CreateTable(
                name: "album_artistas",
                columns: table => new
                {
                    album_artista_id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    album_id = table.Column<int>(type: "integer", nullable: false),
                    artista_id = table.Column<int>(type: "integer", nullable: false),
                    rol = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_album_artistas", x => x.album_artista_id);
                    table.ForeignKey(
                        name: "FK_album_artistas_albumes_album_id",
                        column: x => x.album_id,
                        principalTable: "albumes",
                        principalColumn: "album_id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_album_artistas_artistas_artista_id",
                        column: x => x.artista_id,
                        principalTable: "artistas",
                        principalColumn: "artista_id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "albumes",
                columns: new[] { "album_id", "año_lanzamiento", "discografica", "genero", "titulo" },
                values: new object[,]
                {
                    { 1, 1957, "Ónix", "Pasillo", "Nuestro Juramento" },
                    { 2, 1995, "Sony Music", "Pop latino", "Pies Descalzos" },
                    { 3, 1997, "WEA", "Pop", "Más" },
                    { 4, 2002, "Universal", "Pop rock", "Un Día Normal" },
                    { 5, 1999, "BMG", "Rock", "Bocanada" }
                });

            migrationBuilder.InsertData(
                table: "artistas",
                columns: new[] { "artista_id", "apellido", "fecha_nacimiento", "nacionalidad", "nombre" },
                values: new object[,]
                {
                    { 1, "Jaramillo", new DateOnly(1935, 10, 1), "Ecuatoriana", "Julio" },
                    { 2, "Mebarak", new DateOnly(1977, 2, 2), "Colombiana", "Shakira" },
                    { 3, "Sanz", new DateOnly(1968, 12, 18), "Española", "Alejandro" },
                    { 4, "Aristizábal", new DateOnly(1972, 8, 9), "Colombiana", "Juanes" },
                    { 5, "Cerati", new DateOnly(1959, 8, 11), "Argentina", "Gustavo" }
                });

            migrationBuilder.InsertData(
                table: "album_artistas",
                columns: new[] { "album_artista_id", "album_id", "artista_id", "rol" },
                values: new object[,]
                {
                    { 1, 1, 1, "Principal" },
                    { 2, 2, 2, "Principal" },
                    { 3, 3, 3, "Principal" },
                    { 4, 4, 4, "Principal" },
                    { 5, 4, 5, "Invitado" },
                    { 6, 5, 5, "Principal" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_album_artistas_album_id_artista_id",
                table: "album_artistas",
                columns: new[] { "album_id", "artista_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_album_artistas_artista_id",
                table: "album_artistas",
                column: "artista_id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "album_artistas");

            migrationBuilder.DropTable(
                name: "albumes");

            migrationBuilder.DropTable(
                name: "artistas");
        }
    }
}
