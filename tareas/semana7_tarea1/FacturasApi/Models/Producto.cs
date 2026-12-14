namespace FacturasApi.Models;

// Producto o servicio que se puede facturar (datos mock, sin base de datos).
// AplicaIva = false para productos con tarifa 0 %.
public record Producto(
    int Id,
    string Codigo,
    string Nombre,
    decimal PrecioUnitario,
    bool AplicaIva);
