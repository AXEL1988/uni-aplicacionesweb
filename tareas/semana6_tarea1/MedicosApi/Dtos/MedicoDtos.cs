using System.ComponentModel.DataAnnotations;

namespace MedicosApi.Dtos;

// Fila de la tabla de médicos (incluye el nombre de la especialidad).
public record MedicoDto(
    int Id,
    string Nombres,
    string Apellidos,
    string Cedula,
    string Telefono,
    string Email,
    int EspecialidadId,
    string Especialidad);

// Opción del select de especialidades.
public record EspecialidadDto(int Id, string Nombre, string Descripcion);

// Lo que envía el formulario para registrar un médico.
public class CrearMedicoRequest
{
    [Required(ErrorMessage = "Los nombres son obligatorios.")]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "Entre 2 y 80 caracteres.")]
    public string Nombres { get; set; } = "";

    [Required(ErrorMessage = "Los apellidos son obligatorios.")]
    [StringLength(80, MinimumLength = 2, ErrorMessage = "Entre 2 y 80 caracteres.")]
    public string Apellidos { get; set; } = "";

    [Required(ErrorMessage = "La cédula es obligatoria.")]
    [RegularExpression(@"^\d{10}$", ErrorMessage = "La cédula debe tener 10 dígitos.")]
    public string Cedula { get; set; } = "";

    [Required(ErrorMessage = "El teléfono es obligatorio.")]
    [RegularExpression(@"^09\d{8}$", ErrorMessage = "El teléfono debe tener 10 dígitos y empezar con 09.")]
    public string Telefono { get; set; } = "";

    [Required(ErrorMessage = "El email es obligatorio.")]
    [EmailAddress(ErrorMessage = "El email no es válido.")]
    [StringLength(120, ErrorMessage = "Máximo 120 caracteres.")]
    public string Email { get; set; } = "";

    [Range(1, int.MaxValue, ErrorMessage = "Seleccione una especialidad.")]
    public int EspecialidadId { get; set; }
}
