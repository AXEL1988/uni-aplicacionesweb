using FutbolWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace FutbolWeb.Data;

// Representa la base de datos. Cada DbSet es una tabla.
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> opciones) : base(opciones)
    {
    }

    public DbSet<Campeonato> Campeonatos { get; set; } = default!;
    public DbSet<Categoria> Categorias { get; set; } = default!;
    public DbSet<Jugador> Jugadores { get; set; } = default!;
    public DbSet<Arbitro> Arbitros { get; set; } = default!;
    public DbSet<Resultado> Resultados { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Datos de ejemplo: se insertan al aplicar la migración inicial
        modelBuilder.Entity<Campeonato>().HasData(
            new Campeonato { Id = 1, Nombre = "Copa Uniandes 2026", Sede = "Ambato", FechaInicio = new DateOnly(2026, 9, 5), FechaFin = new DateOnly(2026, 12, 12) },
            new Campeonato { Id = 2, Nombre = "Torneo Interbarrial", Sede = "Quito", FechaInicio = new DateOnly(2026, 10, 3), FechaFin = new DateOnly(2027, 1, 30) });

        modelBuilder.Entity<Categoria>().HasData(
            new Categoria { Id = 1, Nombre = "Sub-18", EdadMinima = 15, EdadMaxima = 18, CampeonatoId = 1 },
            new Categoria { Id = 2, Nombre = "Libre", EdadMinima = 18, EdadMaxima = 35, CampeonatoId = 1 },
            new Categoria { Id = 3, Nombre = "Máster", EdadMinima = 36, EdadMaxima = 55, CampeonatoId = 2 });

        modelBuilder.Entity<Jugador>().HasData(
            new Jugador { Id = 1, Nombre = "Kevin Paredes", Posicion = "Delantero", FechaNacimiento = new DateOnly(2009, 4, 18), CategoriaId = 1 },
            new Jugador { Id = 2, Nombre = "Andrés Villacís", Posicion = "Mediocampista", FechaNacimiento = new DateOnly(2001, 8, 2), CategoriaId = 2 },
            new Jugador { Id = 3, Nombre = "Marco Toapanta", Posicion = "Defensa", FechaNacimiento = new DateOnly(1985, 1, 27), CategoriaId = 3 });

        modelBuilder.Entity<Arbitro>().HasData(
            new Arbitro { Id = 1, Nombre = "Luis Quiroz", Cedula = "1803456789", Telefono = "0991112233", AniosExperiencia = 8 },
            new Arbitro { Id = 2, Nombre = "Jorge Almeida", Cedula = "1712345678", Telefono = "0984445566", AniosExperiencia = 3 });

        modelBuilder.Entity<Resultado>().HasData(
            new Resultado { Id = 1, FechaPartido = new DateOnly(2026, 9, 12), Goles = 2, JugadorId = 1, ArbitroId = 1 },
            new Resultado { Id = 2, FechaPartido = new DateOnly(2026, 9, 19), Goles = 1, JugadorId = 2, ArbitroId = 2 },
            new Resultado { Id = 3, FechaPartido = new DateOnly(2026, 10, 10), Goles = 0, JugadorId = 3, ArbitroId = 1 });
    }
}
