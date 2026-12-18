using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MusicaWeb.Models;

// Un artista puede participar en muchos álbumes (relación muchos a muchos con Album).
[Table("artistas")]
public class Artista
{
    [Key]
    [Column("artista_id")]
    [Display(Name = "Código")]
    public int ArtistaId { get; set; }

    [Column("nombre")]
    [Display(Name = "Nombre")]
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(80, ErrorMessage = "Máximo 80 caracteres.")]
    public string Nombre { get; set; } = "";

    [Column("apellido")]
    [Display(Name = "Apellido")]
    [Required(ErrorMessage = "El apellido es obligatorio.")]
    [StringLength(80, ErrorMessage = "Máximo 80 caracteres.")]
    public string Apellido { get; set; } = "";

    [Column("fecha_nacimiento")]
    [Display(Name = "Fecha de nacimiento")]
    [DataType(DataType.Date)]
    public DateOnly FechaNacimiento { get; set; }

    [Column("nacionalidad")]
    [Display(Name = "Nacionalidad")]
    [Required(ErrorMessage = "La nacionalidad es obligatoria.")]
    [StringLength(60, ErrorMessage = "Máximo 60 caracteres.")]
    public string Nacionalidad { get; set; } = "";

    // Propiedad calculada (no se guarda en la base) para mostrar en listas desplegables
    [NotMapped]
    [Display(Name = "Artista")]
    public string NombreCompleto => $"{Nombre} {Apellido}";

    // Relación: los álbumes en los que participa este artista
    public List<AlbumArtista> AlbumArtistas { get; set; } = new();
}
