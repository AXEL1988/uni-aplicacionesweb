using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MusicaWeb.Models;

// Tabla intermedia de la relación muchos a muchos entre Albumes y Artistas.
// Cada fila dice "este artista participa en este álbum" y con qué rol.
[Table("album_artistas")]
public class AlbumArtista
{
    [Key]
    [Column("album_artista_id")]
    public int AlbumArtistaId { get; set; }

    // Clave foránea hacia albumes
    [Column("album_id")]
    [Display(Name = "Álbum")]
    public int AlbumId { get; set; }

    // Clave foránea hacia artistas
    [Column("artista_id")]
    [Display(Name = "Artista")]
    public int ArtistaId { get; set; }

    [Column("rol")]
    [Display(Name = "Rol")]
    [Required(ErrorMessage = "El rol es obligatorio.")]
    [StringLength(40, ErrorMessage = "Máximo 40 caracteres.")]
    public string Rol { get; set; } = "Principal";

    // Navegación
    [Display(Name = "Álbum")]
    public Album? Album { get; set; }

    [Display(Name = "Artista")]
    public Artista? Artista { get; set; }
}
