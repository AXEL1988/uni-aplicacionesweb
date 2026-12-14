using FacturasApi.Dtos;
using FacturasApi.Pdf;
using FacturasApi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace FacturasApi.Controllers;

[ApiController]
[Route("api/facturas")]
public class FacturasController : ControllerBase
{
    private readonly IFacturaService _facturas;
    private readonly IFacturaPdfService _pdf;
    private readonly OpcionesFactura _opciones;

    public FacturasController(IFacturaService facturas, IFacturaPdfService pdf, IOptions<OpcionesFactura> opciones)
    {
        _facturas = facturas;
        _pdf = pdf;
        _opciones = opciones.Value;
    }

    // GET /api/facturas/configuracion -> 200 con el % de IVA (Angular lo usa para la vista previa)
    [HttpGet("configuracion")]
    public ActionResult<ConfiguracionFacturaDto> Configuracion() => new ConfiguracionFacturaDto(_opciones.PorcentajeIva);

    // POST /api/facturas/pdf -> 200 con el archivo application/pdf | 400 datos inválidos
    [HttpPost("pdf")]
    [Produces("application/pdf")]
    [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult GenerarPdf(GenerarFacturaRequest datos)
    {
        var (factura, errores) = _facturas.Construir(datos);
        if (errores is not null)
        {
            return ValidationProblem(new ValidationProblemDetails(errores));
        }

        var bytes = _pdf.Generar(factura!);
        return File(bytes, "application/pdf", $"factura-{factura!.Numero}.pdf");
    }
}
