using System.ComponentModel.DataAnnotations;

namespace MedicosApi.Dtos;

// Lo que envía el formulario de login.
public class LoginRequest
{
    [Required(ErrorMessage = "El usuario es obligatorio.")]
    [StringLength(30, ErrorMessage = "Máximo 30 caracteres.")]
    public string Usuario { get; set; } = "";

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    [StringLength(100, ErrorMessage = "Máximo 100 caracteres.")]
    public string Password { get; set; } = "";
}

// Datos públicos del usuario con sesión (nunca se devuelve el hash).
public record UsuarioDto(string Usuario, string Nombre, string Rol);

// Respuesta de error de un login fallido.
public record LoginErrorDto(string Mensaje, DateTime? BloqueadoHasta = null);
