using System.ComponentModel.DataAnnotations;

namespace FacturasApi.Dtos;

// Lo que envía Angular para generar la factura: solo IDs y cantidades.
// Los precios, el IVA y los totales los calcula el servidor.
public class GenerarFacturaRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Seleccione un cliente.")]
    public int ClienteId { get; set; }

    [Required(ErrorMessage = "Agregue al menos un producto.")]
    [MinLength(1, ErrorMessage = "Agregue al menos un producto.")]
    [MaxLength(50, ErrorMessage = "Máximo 50 líneas por factura.")]
    public List<ItemFacturaRequest> Items { get; set; } = [];

    [StringLength(300, ErrorMessage = "Máximo 300 caracteres.")]
    public string? Observaciones { get; set; }
}

public class ItemFacturaRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "Producto inválido.")]
    public int ProductoId { get; set; }

    [Range(1, 1000, ErrorMessage = "La cantidad debe estar entre 1 y 1000.")]
    public int Cantidad { get; set; }
}

// Datos que Angular necesita para la vista previa de totales.
public record ConfiguracionFacturaDto(decimal PorcentajeIva);
