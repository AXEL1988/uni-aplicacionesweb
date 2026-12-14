using FacturasApi.Models;
using FacturasApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace FacturasApi.Controllers;

// Listas para los select de Angular (datos mock).
[ApiController]
[Route("api")]
public class CatalogosController : ControllerBase
{
    private readonly IClienteRepository _clientes;
    private readonly IProductoRepository _productos;

    public CatalogosController(IClienteRepository clientes, IProductoRepository productos)
    {
        _clientes = clientes;
        _productos = productos;
    }

    // GET /api/clientes -> 200 con la lista de clientes
    [HttpGet("clientes")]
    public ActionResult<IReadOnlyList<Cliente>> Clientes() => Ok(_clientes.Listar());

    // GET /api/productos -> 200 con la lista de productos
    [HttpGet("productos")]
    public ActionResult<IReadOnlyList<Producto>> Productos() => Ok(_productos.Listar());
}
