using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ClientesWeb.Migrations
{
    /// <inheritdoc />
    public partial class CrearTablaClientes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "clientes",
                columns: table => new
                {
                    id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    cedula = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    nombres = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    apellidos = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    email = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    telefono = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    direccion = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    ciudad = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                    fecha_nacimiento = table.Column<DateOnly>(type: "date", nullable: false),
                    activo = table.Column<bool>(type: "boolean", nullable: false),
                    fecha_registro = table.Column<DateTime>(type: "timestamp without time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_clientes", x => x.id);
                });

            migrationBuilder.InsertData(
                table: "clientes",
                columns: new[] { "id", "activo", "apellidos", "cedula", "ciudad", "direccion", "email", "fecha_nacimiento", "fecha_registro", "nombres", "telefono" },
                values: new object[,]
                {
                    { 1, true, "Pérez Andrade", "1712345678", "Quito", "Av. Amazonas N34-120", "maria.perez@correo.ec", new DateOnly(1995, 3, 14), new DateTime(2026, 11, 15, 9, 0, 0, 0, DateTimeKind.Unspecified), "María Fernanda", "0991234567" },
                    { 2, true, "Zambrano Vera", "0923456789", "Guayaquil", "Cdla. Kennedy Mz. 12 V. 4", "carlos.zambrano@correo.ec", new DateOnly(1990, 11, 2), new DateTime(2026, 11, 15, 9, 0, 0, 0, DateTimeKind.Unspecified), "Carlos Andrés", "0987654321" },
                    { 3, false, "Ordóñez Crespo", "0104567890", "Cuenca", "Calle Larga 5-67", "lucia.ordonez@correo.ec", new DateOnly(2001, 7, 25), new DateTime(2026, 11, 15, 9, 0, 0, 0, DateTimeKind.Unspecified), "Lucía Daniela", "0979998877" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_clientes_cedula",
                table: "clientes",
                column: "cedula",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "clientes");
        }
    }
}
