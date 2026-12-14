using FacturasApi.Dtos;
using FacturasApi.Models;
using FacturasApi.Services;
using Microsoft.Extensions.Options;

namespace FacturasApi.Tests;

// Pruebas unitarias del cálculo de la factura (sin HTTP).
public class FacturaServiceTests
{
    private static FacturaService CrearServicio() => new(
        new ClienteRepositoryMock(),
        new ProductoRepositoryMock(),
        Options.Create(new Empresa { Nombre = "Empresa de prueba", Ruc = "1790000000001" }),
        Options.Create(new OpcionesFactura { PorcentajeIva = 15m }),
        TimeProvider.System);

    private static GenerarFacturaRequest Pedido(int clienteId, params (int ProductoId, int Cantidad)[] items) => new()
    {
        ClienteId = clienteId,
        Items = items.Select(i => new ItemFacturaRequest { ProductoId = i.ProductoId, Cantidad = i.Cantidad }).ToList(),
    };

    [Fact]
    public void CalculaSubtotalesIvaYTotal()
    {
        // Laptop 749.90 x 2 + Mouse 12.75 x 3 (con IVA) + Libro 28.00 x 1 (IVA 0 %)
        var (factura, errores) = CrearServicio().Construir(Pedido(2, (1, 2), (4, 3), (6, 1)));

        Assert.Null(errores);
        Assert.NotNull(factura);
        Assert.Equal(1538.05m, factura.SubtotalConIva);
        Assert.Equal(28.00m, factura.SubtotalSinIva);
        Assert.Equal(230.71m, factura.Iva);          // 1538.05 * 15 % = 230.7075 → 230.71
        Assert.Equal(1796.76m, factura.Total);
        Assert.Equal("Comercial Andina S.A.", factura.Cliente.RazonSocial);
    }

    [Fact]
    public void UnProductoRepetidoSeSumaEnUnaSolaLinea()
    {
        var (factura, _) = CrearServicio().Construir(Pedido(1, (3, 1), (3, 2)));

        var linea = Assert.Single(factura!.Lineas);
        Assert.Equal(3, linea.Cantidad);
        Assert.Equal(163.50m, linea.Subtotal);
    }

    [Fact]
    public void ElNumeroTieneFormatoEstablecimientoPuntoSecuencial()
    {
        var (factura, _) = CrearServicio().Construir(Pedido(1, (1, 1)));

        Assert.Matches(@"^001-001-\d{9}$", factura!.Numero);
    }

    [Fact]
    public void ClienteInexistenteDevuelveError()
    {
        var (factura, errores) = CrearServicio().Construir(Pedido(99, (1, 1)));

        Assert.Null(factura);
        Assert.Contains(nameof(GenerarFacturaRequest.ClienteId), errores!.Keys);
    }

    [Fact]
    public void ProductoInexistenteDevuelveError()
    {
        var (factura, errores) = CrearServicio().Construir(Pedido(1, (999, 1)));

        Assert.Null(factura);
        Assert.Contains(nameof(GenerarFacturaRequest.Items), errores!.Keys);
    }
}
