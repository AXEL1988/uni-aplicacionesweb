using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MusicaWeb.Models;

// Un álbum puede tener uno o varios artistas (relación muchos a muchos con Artista).
[Table("albumes")]
public class Album
{
    [Key]
    [Column("album_id")]
    [Display(Name = "Código")]
    public int AlbumId { get; set; }

    [Column("titulo")]
    [Display(Name = "Título")]
    [Required(ErrorMessage = "El título es obligatorio.")]
    [StringLength(150, ErrorMessage = "Máximo 150 caracteres.")]
    public string Titulo { get; set; } = "";

    [Column("genero")]
    [Display(Name = "Género")]
    [Required(ErrorMessage = "El género es obligatorio.")]
    [StringLength(50, ErrorMessage = "Máximo 50 caracteres.")]
    public string Genero { get; set; } = "";

    [Column("año_lanzamiento")]
    [Display(Name = "Año de lanzamiento")]
    [Range(1900, 2100, ErrorMessage = "El año debe estar entre 1900 y 2100.")]
    public int AnioLanzamiento { get; set; }

    [Column("discografica")]
    [Display(Name = "Discográfica")]
    [Required(ErrorMessage = "La discográfica es obligatoria.")]
    [StringLength(100, ErrorMessage = "Máximo 100 caracteres.")]
    public string Discografica { get; set; } = "";

    // Relación: los artistas que participan en este álbum
    public List<AlbumArtista> AlbumArtistas { get; set; } = new();
}
