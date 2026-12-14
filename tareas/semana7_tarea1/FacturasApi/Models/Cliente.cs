namespace FacturasApi.Models;

// Cliente al que se le emite la factura (datos mock, sin base de datos).
public record Cliente(
    int Id,
    string Identificacion,
    string RazonSocial,
    string Direccion,
    string Telefono,
    string Email);
