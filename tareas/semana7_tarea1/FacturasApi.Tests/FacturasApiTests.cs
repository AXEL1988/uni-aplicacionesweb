using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FacturasApi.Tests;

// Pruebas de integración: levantan la API en memoria y le hacen peticiones HTTP reales.
public class FacturasApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _cliente;

    public FacturasApiTests(WebApplicationFactory<Program> fabrica)
    {
        _cliente = fabrica.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
        });
    }

    [Fact]
    public async Task ListarClientesDevuelveLosMock()
    {
        var clientes = await _cliente.GetFromJsonAsync<JsonElement>("/api/clientes");

        Assert.Equal(5, clientes.GetArrayLength());
    }

    [Fact]
    public async Task ListarProductosDevuelveLosMock()
    {
        var productos = await _cliente.GetFromJsonAsync<JsonElement>("/api/productos");

        Assert.Equal(7, productos.GetArrayLength());
        Assert.True(productos[0].TryGetProperty("precioUnitario", out _));
    }

    [Fact]
    public async Task ConfiguracionDevuelveElPorcentajeDeIva()
    {
        var configuracion = await _cliente.GetFromJsonAsync<JsonElement>("/api/facturas/configuracion");

        Assert.Equal(15m, configuracion.GetProperty("porcentajeIva").GetDecimal());
    }

    [Fact]
    public async Task GenerarPdfDevuelveUnArchivoPdf()
    {
        var respuesta = await _cliente.PostAsJsonAsync("/api/facturas/pdf", new
        {
            clienteId = 2,
            items = new[] { new { productoId = 1, cantidad = 2 }, new { productoId = 6, cantidad = 1 } },
            observaciones = "Pago a 30 días",
        });

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        Assert.Equal("application/pdf", respuesta.Content.Headers.ContentType?.MediaType);
        Assert.StartsWith("factura-001-001-", respuesta.Content.Headers.ContentDisposition?.FileName);

        var bytes = await respuesta.Content.ReadAsByteArrayAsync();
        Assert.True(bytes.Length > 1000);
        Assert.Equal("%PDF", System.Text.Encoding.ASCII.GetString(bytes, 0, 4)); // firma de un PDF
    }

    [Theory]
    [InlineData(99, 1, 1, "ClienteId")]   // cliente inexistente
    [InlineData(0, 1, 1, "ClienteId")]    // sin cliente
    [InlineData(1, 999, 1, "Items")]      // producto inexistente
    [InlineData(1, 1, 0, "Items[0].Cantidad")] // cantidad inválida
    public async Task DatosInvalidosDevuelven400(int clienteId, int productoId, int cantidad, string campo)
    {
        var respuesta = await _cliente.PostAsJsonAsync("/api/facturas/pdf", new
        {
            clienteId,
            items = new[] { new { productoId, cantidad } },
        });

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        var problema = await respuesta.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(problema.GetProperty("errors").TryGetProperty(campo, out _),
            $"Se esperaba un error en '{campo}': {problema}");
    }

    [Fact]
    public async Task SinProductosDevuelve400()
    {
        var respuesta = await _cliente.PostAsJsonAsync("/api/facturas/pdf", new { clienteId = 1, items = Array.Empty<object>() });

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
    }
}
