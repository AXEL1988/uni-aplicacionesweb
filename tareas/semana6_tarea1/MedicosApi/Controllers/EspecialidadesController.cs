using MedicosApi.Dtos;
using MedicosApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace MedicosApi.Controllers;

// Requiere sesión (política global en Program.cs).
[ApiController]
[Route("api/especialidades")]
public class EspecialidadesController : ControllerBase
{
    private readonly IMedicoService _medicos;

    public EspecialidadesController(IMedicoService medicos)
    {
        _medicos = medicos;
    }

    // GET /api/especialidades -> 200 con la lista para el select | 401 sin sesión
    [HttpGet]
    [ProducesResponseType<List<EspecialidadDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<List<EspecialidadDto>>> Listar() => await _medicos.ListarEspecialidadesAsync();
}
