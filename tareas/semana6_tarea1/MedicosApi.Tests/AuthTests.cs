using System.Net;
using System.Net.Http.Json;
using MedicosApi.Dtos;
using Microsoft.Extensions.Time.Testing;

namespace MedicosApi.Tests;

public class AuthTests : IClassFixture<ApiFactory>
{
    private readonly ApiFactory _factory;

    public AuthTests(ApiFactory factory)
    {
        _factory = factory;
    }

    [Fact]
    public async Task Login_correcto_devuelve_200_y_crea_cookie_de_sesion_segura()
    {
        var cliente = _factory.CrearCliente();

        var (respuesta, _) = await cliente.LoginAsync("admin", "Admin123!");

        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        var usuario = await respuesta.Content.ReadFromJsonAsync<UsuarioDto>();
        Assert.Equal("Admin", usuario!.Rol);

        var cookieSesion = ClienteExtensiones.CookieSesion(respuesta).ToLower();
        Assert.Contains("httponly", cookieSesion);
        Assert.Contains("secure", cookieSesion);
        Assert.Contains("samesite=strict", cookieSesion);
    }

    [Fact]
    public async Task Login_con_contrasena_incorrecta_devuelve_401()
    {
        var cliente = _factory.CrearCliente();

        var (respuesta, _) = await cliente.LoginAsync("consulta", "incorrecta");

        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
        var error = await respuesta.Content.ReadFromJsonAsync<LoginErrorDto>();
        Assert.Equal("Usuario o contraseña incorrectos.", error!.Mensaje);
    }

    [Fact]
    public async Task Login_con_campos_vacios_devuelve_400()
    {
        var cliente = _factory.CrearCliente();

        var (respuesta, _) = await cliente.LoginAsync("", "");

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
    }

    [Fact]
    public async Task Login_sin_token_xsrf_devuelve_400()
    {
        var cliente = _factory.CrearCliente();

        var respuesta = await cliente.PostAsJsonAsync("/api/auth/login",
            new { usuario = "admin", password = "Admin123!" });

        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
    }

    [Fact]
    public async Task Cinco_intentos_fallidos_bloquean_la_cuenta_con_429()
    {
        // Usa su propia API para no bloquear al usuario de las demás pruebas.
        using var factory = new ApiFactory();
        var cliente = factory.CrearCliente();

        for (var i = 1; i < 5; i++)
        {
            var (fallido, _) = await cliente.LoginAsync("admin", "mala");
            Assert.Equal(HttpStatusCode.Unauthorized, fallido.StatusCode);
        }

        var (quinto, _) = await cliente.LoginAsync("admin", "mala");
        Assert.Equal((HttpStatusCode)429, quinto.StatusCode);
        Assert.True(quinto.Headers.Contains("Retry-After"));

        // Aunque ahora ponga la contraseña correcta, sigue bloqueado.
        var (correcto, _) = await cliente.LoginAsync("admin", "Admin123!");
        Assert.Equal((HttpStatusCode)429, correcto.StatusCode);
    }

    [Fact]
    public async Task Sesion_sin_cookie_devuelve_401()
    {
        var cliente = _factory.CrearCliente();

        var respuesta = await cliente.GetAsync("/api/auth/sesion");

        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
    }

    [Fact]
    public async Task Logout_invalida_la_sesion_en_el_servidor()
    {
        var cliente = _factory.CrearCliente();
        var (_, token) = await cliente.LoginAsync("consulta", "Consulta123!");

        var sesion = await cliente.GetAsync("/api/auth/sesion");
        Assert.Equal(HttpStatusCode.OK, sesion.StatusCode);

        var logout = await cliente.PostConXsrfAsync("/api/auth/logout", new { }, token);
        Assert.Equal(HttpStatusCode.NoContent, logout.StatusCode);

        var despues = await cliente.GetAsync("/api/auth/sesion");
        Assert.Equal(HttpStatusCode.Unauthorized, despues.StatusCode);
    }

    [Fact]
    public async Task Cookie_robada_deja_de_servir_tras_el_logout()
    {
        var cliente = _factory.CrearCliente();
        var (login, token) = await cliente.LoginAsync("consulta", "Consulta123!");
        var cookieCopiada = ClienteExtensiones.CookieSesion(login).Split(';')[0];

        await cliente.PostConXsrfAsync("/api/auth/logout", new { }, token);

        // Otro cliente intenta usar la cookie copiada.
        var atacante = _factory.CreateClient(new() { BaseAddress = new Uri("https://localhost"), HandleCookies = false });
        var mensaje = new HttpRequestMessage(HttpMethod.Get, "/api/auth/sesion");
        mensaje.Headers.Add("Cookie", cookieCopiada);
        var respuesta = await atacante.SendAsync(mensaje);

        Assert.Equal(HttpStatusCode.Unauthorized, respuesta.StatusCode);
    }

    [Fact]
    public async Task Cada_login_genera_un_id_de_sesion_nuevo()
    {
        var cliente = _factory.CrearCliente();

        var (primero, _) = await cliente.LoginAsync("consulta", "Consulta123!");
        var (segundo, _) = await cliente.LoginAsync("consulta", "Consulta123!");

        Assert.NotEqual(ClienteExtensiones.CookieSesion(primero), ClienteExtensiones.CookieSesion(segundo));
    }

    [Fact]
    public async Task La_sesion_expira_tras_20_minutos_sin_actividad_401()
    {
        var reloj = new FakeTimeProvider(DateTimeOffset.UtcNow);
        using var factory = new ApiFactory { Reloj = reloj };
        var cliente = factory.CrearCliente();
        await cliente.LoginAsync("consulta", "Consulta123!");

        reloj.Advance(TimeSpan.FromMinutes(10));
        Assert.Equal(HttpStatusCode.OK, (await cliente.GetAsync("/api/auth/sesion")).StatusCode);

        reloj.Advance(TimeSpan.FromMinutes(21));
        Assert.Equal(HttpStatusCode.Unauthorized, (await cliente.GetAsync("/api/auth/sesion")).StatusCode);
    }
}
