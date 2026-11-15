using ClientesWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace ClientesWeb.Data;

// Representa la base de datos. Cada DbSet es una tabla.
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> opciones) : base(opciones)
    {
    }

    public DbSet<Cliente> Clientes => Set<Cliente>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Clientes de ejemplo: se insertan al aplicar la migración inicial
        modelBuilder.Entity<Cliente>().HasData(
            new Cliente
            {
                Id = 1,
                Cedula = "1712345678",
                Nombres = "María Fernanda",
                Apellidos = "Pérez Andrade",
                Email = "maria.perez@correo.ec",
                Telefono = "0991234567",
                Direccion = "Av. Amazonas N34-120",
                Ciudad = "Quito",
                FechaNacimiento = new DateOnly(1995, 3, 14),
                Activo = true,
                FechaRegistro = new DateTime(2026, 11, 15, 9, 0, 0)
            },
            new Cliente
            {
                Id = 2,
                Cedula = "0923456789",
                Nombres = "Carlos Andrés",
                Apellidos = "Zambrano Vera",
                Email = "carlos.zambrano@correo.ec",
                Telefono = "0987654321",
                Direccion = "Cdla. Kennedy Mz. 12 V. 4",
                Ciudad = "Guayaquil",
                FechaNacimiento = new DateOnly(1990, 11, 2),
                Activo = true,
                FechaRegistro = new DateTime(2026, 11, 15, 9, 0, 0)
            },
            new Cliente
            {
                Id = 3,
                Cedula = "0104567890",
                Nombres = "Lucía Daniela",
                Apellidos = "Ordóñez Crespo",
                Email = "lucia.ordonez@correo.ec",
                Telefono = "0979998877",
                Direccion = "Calle Larga 5-67",
                Ciudad = "Cuenca",
                FechaNacimiento = new DateOnly(2001, 7, 25),
                Activo = false,
                FechaRegistro = new DateTime(2026, 11, 15, 9, 0, 0)
            });
    }
}
