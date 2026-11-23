using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FutbolWeb.Models;

// Un jugador pertenece a una categoría y tiene muchos resultados.
[Table("jugadores")]
public class Jugador
{
    [Column("id")]
    public int Id { get; set; }

    [Column("nombre")]
    [Display(Name = "Nombre")]
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, ErrorMessage = "Máximo 100 caracteres.")]
    public string Nombre { get; set; } = "";

    [Column("posicion")]
    [Display(Name = "Posición")]
    [Required(ErrorMessage = "La posición es obligatoria.")]
    [StringLength(30, ErrorMessage = "Máximo 30 caracteres.")]
    public string Posicion { get; set; } = "";

    [Column("fecha_nacimiento")]
    [Display(Name = "Fecha de nacimiento")]
    [DataType(DataType.Date)]
    public DateOnly FechaNacimiento { get; set; }

    // Clave foránea hacia categorias
    [Column("categoria_id")]
    [Display(Name = "Categoría")]
    public int CategoriaId { get; set; }

    // Relaciones
    [Display(Name = "Categoría")]
    public Categoria? Categoria { get; set; }

    public List<Resultado> Resultados { get; set; } = new();
}
