using FacturasApi.Models;

namespace FacturasApi.Data;

// Datos de ejemplo en memoria: reemplazan a la base de datos en esta tarea.
public static class DatosMock
{
    public static readonly IReadOnlyList<Cliente> Clientes =
    [
        new(1, "1712345678", "María Fernanda López", "Av. Amazonas N24-03 y Colón, Quito", "0991234567", "maria.lopez@correo.com"),
        new(2, "0923456789001", "Comercial Andina S.A.", "Av. 9 de Octubre 1215, Guayaquil", "042345678", "compras@comercialandina.com"),
        new(3, "0102345678", "Juan Carlos Pérez", "Calle Larga 7-45 y Borrero, Cuenca", "0987654321", "jc.perez@correo.com"),
        new(4, "1790012345001", "Tecnología del Valle Cía. Ltda.", "Av. Interoceánica km 12, Cumbayá", "022890123", "facturacion@tecvalle.com"),
        new(5, "9999999999999", "Consumidor Final", "S/N", "S/N", "S/N"),
    ];

    public static readonly IReadOnlyList<Producto> Productos =
    [
        new(1, "LAP-001", "Laptop 14\" Core i5 16 GB", 749.90m, true),
        new(2, "MON-024", "Monitor 24\" Full HD", 159.00m, true),
        new(3, "TEC-010", "Teclado mecánico inalámbrico", 54.50m, true),
        new(4, "MOU-005", "Mouse óptico USB", 12.75m, true),
        new(5, "SRV-INS", "Servicio de instalación y configuración", 35.00m, true),
        new(6, "LIB-101", "Libro: Programación Web con Angular", 28.00m, false),
        new(7, "CAP-ANG", "Curso de capacitación Angular (8 h)", 120.00m, false),
    ];
}
