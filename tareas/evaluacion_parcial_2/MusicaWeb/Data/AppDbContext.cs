using MusicaWeb.Models;
using Microsoft.EntityFrameworkCore;

namespace MusicaWeb.Data;

// Representa la base de datos. Cada DbSet es una tabla.
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> opciones) : base(opciones)
    {
    }

    public DbSet<Album> Albumes { get; set; } = default!;
    public DbSet<Artista> Artistas { get; set; } = default!;
    public DbSet<AlbumArtista> AlbumArtistas { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Relación muchos a muchos a través de la tabla intermedia album_artistas.
        // Si se borra un álbum o un artista, se borran también sus filas en album_artistas.
        modelBuilder.Entity<AlbumArtista>()
            .HasOne(aa => aa.Album)
            .WithMany(a => a.AlbumArtistas)
            .HasForeignKey(aa => aa.AlbumId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<AlbumArtista>()
            .HasOne(aa => aa.Artista)
            .WithMany(a => a.AlbumArtistas)
            .HasForeignKey(aa => aa.ArtistaId)
            .OnDelete(DeleteBehavior.Cascade);

        // Un mismo artista no puede repetirse en el mismo álbum
        modelBuilder.Entity<AlbumArtista>()
            .HasIndex(aa => new { aa.AlbumId, aa.ArtistaId })
            .IsUnique();

        // Datos de ejemplo: se insertan al aplicar la migración inicial
        modelBuilder.Entity<Artista>().HasData(
            new Artista { ArtistaId = 1, Nombre = "Julio", Apellido = "Jaramillo", FechaNacimiento = new DateOnly(1935, 10, 1), Nacionalidad = "Ecuatoriana" },
            new Artista { ArtistaId = 2, Nombre = "Shakira", Apellido = "Mebarak", FechaNacimiento = new DateOnly(1977, 2, 2), Nacionalidad = "Colombiana" },
            new Artista { ArtistaId = 3, Nombre = "Alejandro", Apellido = "Sanz", FechaNacimiento = new DateOnly(1968, 12, 18), Nacionalidad = "Española" },
            new Artista { ArtistaId = 4, Nombre = "Juanes", Apellido = "Aristizábal", FechaNacimiento = new DateOnly(1972, 8, 9), Nacionalidad = "Colombiana" },
            new Artista { ArtistaId = 5, Nombre = "Gustavo", Apellido = "Cerati", FechaNacimiento = new DateOnly(1959, 8, 11), Nacionalidad = "Argentina" });

        modelBuilder.Entity<Album>().HasData(
            new Album { AlbumId = 1, Titulo = "Nuestro Juramento", Genero = "Pasillo", AnioLanzamiento = 1957, Discografica = "Ónix" },
            new Album { AlbumId = 2, Titulo = "Pies Descalzos", Genero = "Pop latino", AnioLanzamiento = 1995, Discografica = "Sony Music" },
            new Album { AlbumId = 3, Titulo = "Más", Genero = "Pop", AnioLanzamiento = 1997, Discografica = "WEA" },
            new Album { AlbumId = 4, Titulo = "Un Día Normal", Genero = "Pop rock", AnioLanzamiento = 2002, Discografica = "Universal" },
            new Album { AlbumId = 5, Titulo = "Bocanada", Genero = "Rock", AnioLanzamiento = 1999, Discografica = "BMG" });

        modelBuilder.Entity<AlbumArtista>().HasData(
            new AlbumArtista { AlbumArtistaId = 1, AlbumId = 1, ArtistaId = 1, Rol = "Principal" },
            new AlbumArtista { AlbumArtistaId = 2, AlbumId = 2, ArtistaId = 2, Rol = "Principal" },
            new AlbumArtista { AlbumArtistaId = 3, AlbumId = 3, ArtistaId = 3, Rol = "Principal" },
            new AlbumArtista { AlbumArtistaId = 4, AlbumId = 4, ArtistaId = 4, Rol = "Principal" },
            new AlbumArtista { AlbumArtistaId = 5, AlbumId = 4, ArtistaId = 5, Rol = "Invitado" },
            new AlbumArtista { AlbumArtistaId = 6, AlbumId = 5, ArtistaId = 5, Rol = "Principal" });
    }
}
