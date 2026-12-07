using System.Net;
using System.Net.Http.Json;
using MedicosApi.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace MedicosApi.Tests;

public class MedicosTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    public MedicosTests(ApiFactory factory)
    {
        _factory = factory;
    }

    private static object MedicoValido(string cedula) => new
    {
        nombres = "Ana",
        apellidos = "Torres",
        cedula,
        telefono = "0991112233",
        email = "ana.torres@clinica.ec",
        especialidadId = 5
    };

    [Fact]
    public async Task Listar_medicos_sin_sesion_devuelve_401()
    {
        var cliente = _factory.CrearCliente();

        var respuesta = await cliente.GetAsync("/api/medicos");

        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
    }

    [Fact]
    public async Task Listar_medicos_con_sesion_devuelve_200_con_especialidad()
    {
        var cliente = _factory.CrearCliente();
        await cliente.LoginAsync("consulta", "Consulta123!");

        var medicos = await cliente.GetFromJsonAsync<List<MedicoDto>>("/api/medicos");

        Assert.NotNull(medicos);
        Assert.Contains(medicos, m => m.Cedula == "1804567890" && m.Especialidad == "Cardiología");
    }

    [Fact]
    public async Task Listar_especialidades_con_sesion_devuelve_200()
    {
        var cliente = _factory.CrearCliente();
        await cliente.LoginAsync("consulta", "Consulta123!");

        var especialidades = await cliente.GetFromJsonAsync<List<EspecialidadDto>>("/api/especialidades");

        Assert.Equal(5, especialidades!.Count);
    }

    [Fact]
    public async Task Usuario_consulta_no_puede_crear_medicos_403()
    {
        var cliente = _factory.CrearCliente();
        var (_, token) = await cliente.LoginAsync("consulta", "Consulta123!");

        var respuesta = await cliente.PostConXsrfAsync("/api/medicos", MedicoValido("1100000001"), token);

        Assert.Equal(HttpStatusCode.Forbidden, respuesta.StatusCode);
    }

    [Fact]
    public async Task Admin_crea_medico_201_y_aparece_en_la_lista()
    {
        var cliente = _factory.CrearCliente();
        var (_, token) = await cliente.LoginAsync("admin", "Admin123!");

        var respuesta = await cliente.PostConXsrfAsync("/api/medicos", MedicoValido("1100000002"), token);

        Assert.Equal(HttpStatusCode.Created, respuesta.StatusCode);
        var creado = await respuesta.Content.ReadFromJsonAsync<MedicoDto>();
        Assert.Equal("Dermatología", creado!.Especialidad);

        var medicos = await cliente.GetFromJsonAsync<List<MedicoDto>>("/api/medicos");
        Assert.Contains(medicos!, m => m.Cedula == "1100000002");
    }

    [Fact]
    public async Task Crear_medico_con_datos_invalidos_devuelve_400_con_errores()
    {
        var cliente = _factory.CrearCliente();
        var (_, token) = await cliente.LoginAsync("admin", "Admin123!");

        var respuesta = await cliente.PostConXsrfAsync("/api/medicos", new
        {
            nombres = "",
            apellidos = "X",
            cedula = "123",
            telefono = "abc",
            email = "no-es-email",
            especialidadId = 0
        }, token);

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        var problema = await respuesta.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.Contains("Cedula", problema!.Errors.Keys);
        Assert.Contains("EspecialidadId", problema.Errors.Keys);
    }

    [Fact]
    public async Task Crear_medico_con_cedula_repetida_devuelve_400()
    {
        var cliente = _factory.CrearCliente();
        var (_, token) = await cliente.LoginAsync("admin", "Admin123!");

        var respuesta = await cliente.PostConXsrfAsync("/api/medicos", MedicoValido("1804567890"), token);

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        var problema = await respuesta.Content.ReadFromJsonAsync<ValidationProblemDetails>();
        Assert.Equal("Ya existe un médico con esa cédula.", problema!.Errors["Cedula"][0]);
    }

    [Fact]
    public async Task Crear_medico_sin_token_xsrf_devuelve_400()
    {
        var cliente = _factory.CrearCliente();
        await cliente.LoginAsync("admin", "Admin123!");

        var respuesta = await cliente.PostAsJsonAsync("/api/medicos", MedicoValido("1100000003"));

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
    }
}
