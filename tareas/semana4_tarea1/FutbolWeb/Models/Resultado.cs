using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FutbolWeb.Models;

// Resultado de un jugador en un partido, dirigido por un árbitro.
[Table("resultados")]
public class Resultado
{
    [Column("id")]
    public int Id { get; set; }

    [Column("fecha_partido")]
    [Display(Name = "Fecha del partido")]
    [DataType(DataType.Date)]
    public DateOnly FechaPartido { get; set; }

    [Column("goles")]
    [Display(Name = "Goles")]
    [Range(0, 20, ErrorMessage = "Los goles deben estar entre 0 y 20.")]
    public int Goles { get; set; }

    // Clave foránea hacia jugadores
    [Column("jugador_id")]
    [Display(Name = "Jugador")]
    public int JugadorId { get; set; }

    // Clave foránea hacia arbitros
    [Column("arbitro_id")]
    [Display(Name = "Árbitro")]
    public int ArbitroId { get; set; }

    // Relaciones
    [Display(Name = "Jugador")]
    public Jugador? Jugador { get; set; }

    [Display(Name = "Árbitro")]
    public Arbitro? Arbitro { get; set; }
}
