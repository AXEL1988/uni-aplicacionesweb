using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MedicosApi.Migrations
{
    /// <inheritdoc />
    public partial class CrearTablas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "especialidades",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                    descripcion = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_especialidades", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "usuarios",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombre_usuario = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    nombre_completo = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    password_hash = table.Column<string>(type: "text", nullable: false),
                    rol = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: false),
                    intentos_fallidos = table.Column<int>(type: "integer", nullable: false),
                    bloqueado_hasta = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_usuarios", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "medicos",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    nombres = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    apellidos = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    cedula = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    telefono = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    email = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                    especialidad_id = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_medicos", x => x.id);
                    table.ForeignKey(
                        name: "FK_medicos_especialidades_especialidad_id",
                        column: x => x.especialidad_id,
                        principalTable: "especialidades",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "especialidades",
                columns: new[] { "id", "descripcion", "nombre" },
                values: new object[,]
                {
                    { 1, "Atención primaria y control de salud", "Medicina General" },
                    { 2, "Enfermedades del corazón y del sistema circulatorio", "Cardiología" },
                    { 3, "Atención de niños y adolescentes", "Pediatría" },
                    { 4, "Lesiones de huesos, músculos y articulaciones", "Traumatología" },
                    { 5, "Enfermedades de la piel", "Dermatología" }
                });

            migrationBuilder.InsertData(
                table: "usuarios",
                columns: new[] { "id", "bloqueado_hasta", "intentos_fallidos", "nombre_completo", "nombre_usuario", "password_hash", "rol" },
                values: new object[,]
                {
                    { 1, null, 0, "Administrador", "admin", "AQAAAAIAAYagAAAAEALX4WEwnDpjlbbjAMw3cAsujkyRctHhqwm/7GUEJRevBh0pNLLmM4dch6cEtAdInw==", "Admin" },
                    { 2, null, 0, "Usuario de consulta", "consulta", "AQAAAAIAAYagAAAAEHxtdhiNUB13du9eqHzXUx/+3ll6sH3GKjTCVLK+4bz3EAyGbHXHK9FC22LG2Fk1Tg==", "Consulta" }
                });

            migrationBuilder.InsertData(
                table: "medicos",
                columns: new[] { "id", "apellidos", "cedula", "email", "especialidad_id", "nombres", "telefono" },
                values: new object[,]
                {
                    { 1, "Sánchez Ortiz", "1804567890", "mjsanchez@clinica.ec", 2, "María José", "0991234567" },
                    { 2, "Villalba Ruiz", "1712345678", "cvillalba@clinica.ec", 3, "Carlos Andrés", "0987654321" },
                    { 3, "Paredes Mena", "1803344556", "lparedes@clinica.ec", 1, "Lucía", "0974455667" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_especialidades_nombre",
                table: "especialidades",
                column: "nombre",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_medicos_cedula",
                table: "medicos",
                column: "cedula",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_medicos_especialidad_id",
                table: "medicos",
                column: "especialidad_id");

            migrationBuilder.CreateIndex(
                name: "IX_usuarios_nombre_usuario",
                table: "usuarios",
                column: "nombre_usuario",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "medicos");

            migrationBuilder.DropTable(
                name: "usuarios");

            migrationBuilder.DropTable(
                name: "especialidades");
        }
    }
}
