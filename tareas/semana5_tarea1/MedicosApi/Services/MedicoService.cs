using MedicosApi.Data;
using MedicosApi.Dtos;
using MedicosApi.Models;
using Microsoft.EntityFrameworkCore;

namespace MedicosApi.Services;

public interface IMedicoService
{
    Task<List<MedicoDto>> ListarAsync();
    Task<List<EspecialidadDto>> ListarEspecialidadesAsync();
    Task<(MedicoDto? Medico, Dictionary<string, string[]>? Errores)> CrearAsync(CrearMedicoRequest datos);
}

// Lógica de negocio de médicos y especialidades (seleccionar e insertar).
public class MedicoService : IMedicoService
{
    private readonly AppDbContext _db;

    public MedicoService(AppDbContext db)
    {
        _db = db;
    }

    // SELECT de médicos con su especialidad (JOIN), ordenados por apellido.
    public Task<List<MedicoDto>> ListarAsync() =>
        _db.Medicos
            .AsNoTracking()
            .OrderBy(m => m.Apellidos).ThenBy(m => m.Nombres)
            .Select(m => new MedicoDto(
                m.Id, m.Nombres, m.Apellidos, m.Cedula, m.Telefono, m.Email,
                m.EspecialidadId, m.Especialidad!.Nombre))
            .ToListAsync();

    // SELECT de especialidades para llenar el combo del formulario.
    public Task<List<EspecialidadDto>> ListarEspecialidadesAsync() =>
        _db.Especialidades
            .AsNoTracking()
            .OrderBy(e => e.Nombre)
            .Select(e => new EspecialidadDto(e.Id, e.Nombre, e.Descripcion))
            .ToListAsync();

    // INSERT de un médico. Devuelve errores de validación de negocio si los hay.
    public async Task<(MedicoDto? Medico, Dictionary<string, string[]>? Errores)> CrearAsync(CrearMedicoRequest datos)
    {
        var errores = new Dictionary<string, string[]>();

        var especialidad = await _db.Especialidades.FindAsync(datos.EspecialidadId);
        if (especialidad is null)
        {
            errores[nameof(datos.EspecialidadId)] = ["La especialidad seleccionada no existe."];
        }

        var cedula = datos.Cedula.Trim();
        if (await _db.Medicos.AnyAsync(m => m.Cedula == cedula))
        {
            errores[nameof(datos.Cedula)] = ["Ya existe un médico con esa cédula."];
        }

        if (errores.Count > 0)
        {
            return (null, errores);
        }

        var medico = new Medico
        {
            Nombres = datos.Nombres.Trim(),
            Apellidos = datos.Apellidos.Trim(),
            Cedula = cedula,
            Telefono = datos.Telefono.Trim(),
            Email = datos.Email.Trim().ToLower(),
            EspecialidadId = datos.EspecialidadId
        };

        _db.Medicos.Add(medico);
        await _db.SaveChangesAsync();

        return (new MedicoDto(medico.Id, medico.Nombres, medico.Apellidos, medico.Cedula,
            medico.Telefono, medico.Email, medico.EspecialidadId, especialidad!.Nombre), null);
    }
}
