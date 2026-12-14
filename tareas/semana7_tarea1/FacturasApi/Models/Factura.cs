namespace FacturasApi.Models;

// Datos del emisor (vienen de appsettings.json, sección "Empresa").
public class Empresa
{
    public string Nombre { get; set; } = "";
    public string Ruc { get; set; } = "";
    public string Direccion { get; set; } = "";
    public string Telefono { get; set; } = "";
    public string Email { get; set; } = "";
}

// Una línea de la factura: el precio se toma del producto del servidor, nunca del navegador.
public record LineaFactura(Producto Producto, int Cantidad, decimal Subtotal);

// Factura ya calculada, lista para convertirse en PDF.
public record Factura(
    string Numero,
    DateTimeOffset Fecha,
    Empresa Emisor,
    Cliente Cliente,
    IReadOnlyList<LineaFactura> Lineas,
    decimal PorcentajeIva,
    decimal SubtotalConIva,
    decimal SubtotalSinIva,
    decimal Iva,
    decimal Total,
    string? Observaciones);
