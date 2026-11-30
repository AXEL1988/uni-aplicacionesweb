using MedicosApi.Dtos;
using MedicosApi.Models;
using MedicosApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MedicosApi.Controllers;

// Todas las acciones requieren sesión (política global en Program.cs).
[ApiController]
[Route("api/medicos")]
public class MedicosController : ControllerBase
{
    private readonly IMedicoService _medicos;

    public MedicosController(IMedicoService medicos)
    {
        _medicos = medicos;
    }

    // GET /api/medicos -> 200 con la lista | 401 sin sesión
    [HttpGet]
    [ProducesResponseType<List<MedicoDto>>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<List<MedicoDto>>> Listar() => await _medicos.ListarAsync();

    // POST /api/medicos -> 201 creado | 400 datos inválidos | 401 sin sesión | 403 sin permiso
    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType<MedicoDto>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> Crear(CrearMedicoRequest datos)
    {
        var (medico, errores) = await _medicos.CrearAsync(datos);
        if (errores is not null)
        {
            return ValidationProblem(new ValidationProblemDetails(errores));
        }
        return Created($"/api/medicos/{medico!.Id}", medico);
    }
}
