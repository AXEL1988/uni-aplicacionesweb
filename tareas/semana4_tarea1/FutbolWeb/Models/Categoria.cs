using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FutbolWeb.Models;

// Una categoría pertenece a un campeonato y tiene muchos jugadores.
[Table("categorias")]
public class Categoria
{
    [Column("id")]
    public int Id { get; set; }

    [Column("nombre")]
    [Display(Name = "Nombre")]
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(50, ErrorMessage = "Máximo 50 caracteres.")]
    public string Nombre { get; set; } = "";

    [Column("edad_minima")]
    [Display(Name = "Edad mínima")]
    [Range(5, 60, ErrorMessage = "La edad debe estar entre 5 y 60.")]
    public int EdadMinima { get; set; }

    [Column("edad_maxima")]
    [Display(Name = "Edad máxima")]
    [Range(5, 60, ErrorMessage = "La edad debe estar entre 5 y 60.")]
    public int EdadMaxima { get; set; }

    // Clave foránea hacia campeonatos
    [Column("campeonato_id")]
    [Display(Name = "Campeonato")]
    public int CampeonatoId { get; set; }

    // Relaciones
    [Display(Name = "Campeonato")]
    public Campeonato? Campeonato { get; set; }

    public List<Jugador> Jugadores { get; set; } = new();
}
