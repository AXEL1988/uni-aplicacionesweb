using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FutbolWeb.Models;

// Un árbitro dirige muchos partidos (resultados).
[Table("arbitros")]
public class Arbitro
{
    [Column("id")]
    public int Id { get; set; }

    [Column("nombre")]
    [Display(Name = "Nombre")]
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, ErrorMessage = "Máximo 100 caracteres.")]
    public string Nombre { get; set; } = "";

    [Column("cedula")]
    [Display(Name = "Cédula")]
    [Required(ErrorMessage = "La cédula es obligatoria.")]
    [RegularExpression(@"^\d{10}$", ErrorMessage = "La cédula debe tener 10 dígitos.")]
    [StringLength(10)]
    public string Cedula { get; set; } = "";

    [Column("telefono")]
    [Display(Name = "Teléfono")]
    [Required(ErrorMessage = "El teléfono es obligatorio.")]
    [RegularExpression(@"^\d{9,10}$", ErrorMessage = "El teléfono debe tener 9 o 10 dígitos.")]
    [StringLength(10)]
    public string Telefono { get; set; } = "";

    [Column("anios_experiencia")]
    [Display(Name = "Años de experiencia")]
    [Range(0, 50, ErrorMessage = "Debe estar entre 0 y 50.")]
    public int AniosExperiencia { get; set; }

    // Relación: los resultados de los partidos que dirigió
    public List<Resultado> Resultados { get; set; } = new();
}
