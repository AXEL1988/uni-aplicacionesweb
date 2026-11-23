using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FutbolWeb.Models;

// Un campeonato tiene muchas categorías.
[Table("campeonatos")]
public class Campeonato
{
    [Column("id")]
    public int Id { get; set; }

    [Column("nombre")]
    [Display(Name = "Nombre")]
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, ErrorMessage = "Máximo 100 caracteres.")]
    public string Nombre { get; set; } = "";

    [Column("sede")]
    [Display(Name = "Sede")]
    [Required(ErrorMessage = "La sede es obligatoria.")]
    [StringLength(80, ErrorMessage = "Máximo 80 caracteres.")]
    public string Sede { get; set; } = "";

    [Column("fecha_inicio")]
    [Display(Name = "Fecha de inicio")]
    [DataType(DataType.Date)]
    public DateOnly FechaInicio { get; set; }

    [Column("fecha_fin")]
    [Display(Name = "Fecha de fin")]
    [DataType(DataType.Date)]
    public DateOnly FechaFin { get; set; }

    // Relación: las categorías de este campeonato
    public List<Categoria> Categorias { get; set; } = new();
}
