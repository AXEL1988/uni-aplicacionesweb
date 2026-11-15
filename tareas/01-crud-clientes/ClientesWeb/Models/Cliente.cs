using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace ClientesWeb.Models;

// Entidad Cliente. EF Core crea la tabla "clientes" a partir de esta clase (code first).
[Table("clientes")]
[Index(nameof(Cedula), IsUnique = true)] // la cédula no se puede repetir
public class Cliente
{
    [Column("id")]
    public int Id { get; set; }

    [Column("cedula")]
    [Display(Name = "Cédula")]
    [Required(ErrorMessage = "La cédula es obligatoria.")]
    [RegularExpression(@"^\d{10}$", ErrorMessage = "La cédula debe tener 10 dígitos.")]
    [StringLength(10)]
    public string Cedula { get; set; } = "";

    [Column("nombres")]
    [Display(Name = "Nombres")]
    [Required(ErrorMessage = "Los nombres son obligatorios.")]
    [StringLength(100, ErrorMessage = "Máximo 100 caracteres.")]
    public string Nombres { get; set; } = "";

    [Column("apellidos")]
    [Display(Name = "Apellidos")]
    [Required(ErrorMessage = "Los apellidos son obligatorios.")]
    [StringLength(100, ErrorMessage = "Máximo 100 caracteres.")]
    public string Apellidos { get; set; } = "";

    [Column("email")]
    [Display(Name = "Correo electrónico")]
    [Required(ErrorMessage = "El correo es obligatorio.")]
    [EmailAddress(ErrorMessage = "El correo no es válido.")]
    [StringLength(150, ErrorMessage = "Máximo 150 caracteres.")]
    public string Email { get; set; } = "";

    [Column("telefono")]
    [Display(Name = "Teléfono")]
    [Required(ErrorMessage = "El teléfono es obligatorio.")]
    [RegularExpression(@"^\d{9,10}$", ErrorMessage = "El teléfono debe tener 9 o 10 dígitos.")]
    [StringLength(10)]
    public string Telefono { get; set; } = "";

    [Column("direccion")]
    [Display(Name = "Dirección")]
    [Required(ErrorMessage = "La dirección es obligatoria.")]
    [StringLength(200, ErrorMessage = "Máximo 200 caracteres.")]
    public string Direccion { get; set; } = "";

    [Column("ciudad")]
    [Display(Name = "Ciudad")]
    [Required(ErrorMessage = "La ciudad es obligatoria.")]
    [StringLength(80, ErrorMessage = "Máximo 80 caracteres.")]
    public string Ciudad { get; set; } = "";

    [Column("fecha_nacimiento")]
    [Display(Name = "Fecha de nacimiento")]
    [Required(ErrorMessage = "La fecha de nacimiento es obligatoria.")]
    [DataType(DataType.Date)]
    public DateOnly? FechaNacimiento { get; set; }

    [Column("activo")]
    [Display(Name = "Activo")]
    public bool Activo { get; set; } = true;

    // La pone el sistema al crear el cliente; no se edita desde el formulario
    [Column("fecha_registro", TypeName = "timestamp without time zone")]
    [Display(Name = "Fecha de registro")]
    public DateTime FechaRegistro { get; set; }
}
