using System.ComponentModel.DataAnnotations.Schema;

namespace MedicosApi.Models;

// Una especialidad (Cardiología, Pediatría...) tiene muchos médicos.
[Table("especialidades")]
public class Especialidad
{
    [Column("id")]
    public int Id { get; set; }

    [Column("nombre")]
    public string Nombre { get; set; } = "";

    [Column("descripcion")]
    public string Descripcion { get; set; } = "";

    public List<Medico> Medicos { get; set; } = new();
}
