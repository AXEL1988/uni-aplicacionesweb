using System.ComponentModel.DataAnnotations.Schema;

namespace MedicosApi.Models;

// Un médico pertenece a una especialidad.
[Table("medicos")]
public class Medico
{
    [Column("id")]
    public int Id { get; set; }

    [Column("nombres")]
    public string Nombres { get; set; } = "";

    [Column("apellidos")]
    public string Apellidos { get; set; } = "";

    [Column("cedula")]
    public string Cedula { get; set; } = "";

    [Column("telefono")]
    public string Telefono { get; set; } = "";

    [Column("email")]
    public string Email { get; set; } = "";

    // Clave foránea hacia especialidades
    [Column("especialidad_id")]
    public int EspecialidadId { get; set; }

    public Especialidad? Especialidad { get; set; }
}
