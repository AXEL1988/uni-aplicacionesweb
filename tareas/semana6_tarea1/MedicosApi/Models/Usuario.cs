using System.ComponentModel.DataAnnotations.Schema;

namespace MedicosApi.Models;

// Usuario que puede iniciar sesión. La contraseña se guarda como hash, nunca en texto plano.
[Table("usuarios")]
public class Usuario
{
    [Column("id")]
    public int Id { get; set; }

    [Column("nombre_usuario")]
    public string NombreUsuario { get; set; } = "";

    [Column("nombre_completo")]
    public string NombreCompleto { get; set; } = "";

    [Column("password_hash")]
    public string PasswordHash { get; set; } = "";

    // "Admin" puede registrar médicos; "Consulta" solo puede verlos.
    [Column("rol")]
    public string Rol { get; set; } = Roles.Consulta;

    // Control de reintentos: tras varios intentos fallidos la cuenta se bloquea un rato.
    [Column("intentos_fallidos")]
    public int IntentosFallidos { get; set; }

    [Column("bloqueado_hasta")]
    public DateTime? BloqueadoHasta { get; set; }
}

public static class Roles
{
    public const string Admin = "Admin";
    public const string Consulta = "Consulta";
}
