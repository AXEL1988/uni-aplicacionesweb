using MedicosApi.Models;
using Microsoft.EntityFrameworkCore;

namespace MedicosApi.Data;

// Representa la base de datos. Cada DbSet es una tabla.
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> opciones) : base(opciones)
    {
    }

    public DbSet<Especialidad> Especialidades { get; set; } = default!;
    public DbSet<Medico> Medicos { get; set; } = default!;
    public DbSet<Usuario> Usuarios { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Especialidad>(e =>
        {
            e.Property(x => x.Nombre).HasMaxLength(60);
            e.Property(x => x.Descripcion).HasMaxLength(200);
            e.HasIndex(x => x.Nombre).IsUnique();
        });

        modelBuilder.Entity<Medico>(e =>
        {
            e.Property(x => x.Nombres).HasMaxLength(80);
            e.Property(x => x.Apellidos).HasMaxLength(80);
            e.Property(x => x.Cedula).HasMaxLength(10);
            e.Property(x => x.Telefono).HasMaxLength(10);
            e.Property(x => x.Email).HasMaxLength(120);
            e.HasIndex(x => x.Cedula).IsUnique();
            e.HasOne(x => x.Especialidad)
                .WithMany(x => x.Medicos)
                .HasForeignKey(x => x.EspecialidadId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Usuario>(e =>
        {
            e.Property(x => x.NombreUsuario).HasMaxLength(30);
            e.Property(x => x.NombreCompleto).HasMaxLength(100);
            e.Property(x => x.Rol).HasMaxLength(20);
            e.HasIndex(x => x.NombreUsuario).IsUnique();
        });

        // Datos de ejemplo: se insertan al aplicar la migración inicial
        modelBuilder.Entity<Especialidad>().HasData(
            new Especialidad { Id = 1, Nombre = "Medicina General", Descripcion = "Atención primaria y control de salud" },
            new Especialidad { Id = 2, Nombre = "Cardiología", Descripcion = "Enfermedades del corazón y del sistema circulatorio" },
            new Especialidad { Id = 3, Nombre = "Pediatría", Descripcion = "Atención de niños y adolescentes" },
            new Especialidad { Id = 4, Nombre = "Traumatología", Descripcion = "Lesiones de huesos, músculos y articulaciones" },
            new Especialidad { Id = 5, Nombre = "Dermatología", Descripcion = "Enfermedades de la piel" });

        modelBuilder.Entity<Medico>().HasData(
            new Medico { Id = 1, Nombres = "María José", Apellidos = "Sánchez Ortiz", Cedula = "1804567890", Telefono = "0991234567", Email = "mjsanchez@clinica.ec", EspecialidadId = 2 },
            new Medico { Id = 2, Nombres = "Carlos Andrés", Apellidos = "Villalba Ruiz", Cedula = "1712345678", Telefono = "0987654321", Email = "cvillalba@clinica.ec", EspecialidadId = 3 },
            new Medico { Id = 3, Nombres = "Lucía", Apellidos = "Paredes Mena", Cedula = "1803344556", Telefono = "0974455667", Email = "lparedes@clinica.ec", EspecialidadId = 1 });

        // Usuarios de demostración (contraseñas: Admin123! y Consulta123!). Solo se guarda el hash.
        modelBuilder.Entity<Usuario>().HasData(
            new Usuario
            {
                Id = 1,
                NombreUsuario = "admin",
                NombreCompleto = "Administrador",
                Rol = Roles.Admin,
                PasswordHash = "AQAAAAIAAYagAAAAEALX4WEwnDpjlbbjAMw3cAsujkyRctHhqwm/7GUEJRevBh0pNLLmM4dch6cEtAdInw=="
            },
            new Usuario
            {
                Id = 2,
                NombreUsuario = "consulta",
                NombreCompleto = "Usuario de consulta",
                Rol = Roles.Consulta,
                PasswordHash = "AQAAAAIAAYagAAAAEHxtdhiNUB13du9eqHzXUx/+3ll6sH3GKjTCVLK+4bz3EAyGbHXHK9FC22LG2Fk1Tg=="
            });
    }
}
