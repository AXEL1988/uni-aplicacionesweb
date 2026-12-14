using FacturasApi.Dtos;
using FacturasApi.Models;
using Microsoft.Extensions.Options;

namespace FacturasApi.Services;

public class OpcionesFactura
{
    public decimal PorcentajeIva { get; set; } = 15m;
    public string Establecimiento { get; set; } = "001";
    public string PuntoEmision { get; set; } = "001";
}

public interface IFacturaService
{
    // Devuelve la factura calculada o los errores de validación por campo.
    (Factura? Factura, Dictionary<string, string[]>? Errores) Construir(GenerarFacturaRequest datos);
}

// Arma la factura: busca cliente y productos, calcula subtotales, IVA y total, y asigna el número.
public class FacturaService : IFacturaService
{
    private readonly IClienteRepository _clientes;
    private readonly IProductoRepository _productos;
    private readonly Empresa _empresa;
    private readonly OpcionesFactura _opciones;
    private readonly TimeProvider _reloj;

    // Secuencial en memoria (se reinicia al reiniciar la API; con BD sería una secuencia).
    private static int _secuencial;

    public FacturaService(
        IClienteRepository clientes,
        IProductoRepository productos,
        IOptions<Empresa> empresa,
        IOptions<OpcionesFactura> opciones,
        TimeProvider reloj)
    {
        _clientes = clientes;
        _productos = productos;
        _empresa = empresa.Value;
        _opciones = opciones.Value;
        _reloj = reloj;
    }

    public (Factura? Factura, Dictionary<string, string[]>? Errores) Construir(GenerarFacturaRequest datos)
    {
        var errores = new Dictionary<string, string[]>();

        var cliente = _clientes.Buscar(datos.ClienteId);
        if (cliente is null)
        {
            errores[nameof(datos.ClienteId)] = ["El cliente no existe."];
        }

        // Si el mismo producto viene dos veces se suman las cantidades en una sola línea.
        var lineas = new List<LineaFactura>();
        foreach (var grupo in datos.Items.GroupBy(i => i.ProductoId))
        {
            var producto = _productos.Buscar(grupo.Key);
            if (producto is null)
            {
                errores[nameof(datos.Items)] = [$"El producto {grupo.Key} no existe."];
                continue;
            }

            var cantidad = grupo.Sum(i => i.Cantidad);
            var subtotal = Redondear(producto.PrecioUnitario * cantidad);
            lineas.Add(new LineaFactura(producto, cantidad, subtotal));
        }

        if (errores.Count > 0)
        {
            return (null, errores);
        }

        var subtotalConIva = lineas.Where(l => l.Producto.AplicaIva).Sum(l => l.Subtotal);
        var subtotalSinIva = lineas.Where(l => !l.Producto.AplicaIva).Sum(l => l.Subtotal);
        // El IVA se calcula sobre la base total (no sumando el IVA de cada línea) para evitar
        // diferencias de centavos por redondeo.
        var iva = Redondear(subtotalConIva * _opciones.PorcentajeIva / 100m);

        var numero = $"{_opciones.Establecimiento}-{_opciones.PuntoEmision}-{Interlocked.Increment(ref _secuencial):D9}";

        var factura = new Factura(
            numero,
            _reloj.GetLocalNow(),
            _empresa,
            cliente!,
            lineas,
            _opciones.PorcentajeIva,
            subtotalConIva,
            subtotalSinIva,
            iva,
            subtotalConIva + subtotalSinIva + iva,
            string.IsNullOrWhiteSpace(datos.Observaciones) ? null : datos.Observaciones.Trim());

        return (factura, null);
    }

    private static decimal Redondear(decimal valor) => Math.Round(valor, 2, MidpointRounding.AwayFromZero);
}
