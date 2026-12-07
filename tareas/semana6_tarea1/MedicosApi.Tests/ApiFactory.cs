using System.Net.Http.Json;
using MedicosApi.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace MedicosApi.Tests;

// Levanta la API completa en memoria, cambiando PostgreSQL por una base de datos en memoria.
public class ApiFactory : WebApplicationFactory<Program>
{
    private readonly string _nombreBase = "pruebas-" + Guid.NewGuid();

    // Reloj simulado opcional, para probar la expiración de la sesión.
    public TimeProvider? Reloj { get; init; }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        // Valor ficticio: solo para que Program.cs no falle; nunca se conecta.
        builder.UseSetting("ConnectionStrings:Postgres", "Host=no-se-usa");

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<AppDbContext>>();
            services.AddDbContext<AppDbContext>(o => o.UseInMemoryDatabase(_nombreBase));

            if (Reloj is not null)
            {
                services.RemoveAll<TimeProvider>();
                services.AddSingleton(Reloj);
            }

            // Crea la base con los datos de ejemplo (HasData).
            using var scope = services.BuildServiceProvider().CreateScope();
            scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.EnsureCreated();
        });
    }

    // Cliente HTTPS que guarda cookies, como un navegador (la cookie de sesión es Secure).
    public HttpClient CrearCliente() => CreateClient(new WebApplicationFactoryClientOptions
    {
        BaseAddress = new Uri("https://localhost"),
        HandleCookies = true,
        AllowAutoRedirect = false
    });
}

// Ayudas para imitar lo que hace Angular: pedir el token XSRF y reenviarlo en la cabecera.
public static class ClienteExtensiones
{
    public static string? TokenDe(HttpResponseMessage respuesta)
    {
        if (!respuesta.Headers.TryGetValues("Set-Cookie", out var cookies)) return null;
        var cookie = cookies.FirstOrDefault(c => c.StartsWith("XSRF-TOKEN="));
        return cookie?.Split(';')[0]["XSRF-TOKEN=".Length..];
    }

    // Cookie de sesión vigente que llegó en la respuesta (ignora la que borra la sesión anterior).
    public static string CookieSesion(HttpResponseMessage respuesta) =>
        respuesta.Headers.GetValues("Set-Cookie")
            .Last(c => c.StartsWith("MedicosApp.Sesion=") && !c.StartsWith("MedicosApp.Sesion=;"));

    public static async Task<string> ObtenerXsrfAsync(this HttpClient cliente)
    {
        var respuesta = await cliente.GetAsync("/api/auth/xsrf");
        return TokenDe(respuesta) ?? throw new InvalidOperationException("No llegó la cookie XSRF-TOKEN");
    }

    public static Task<HttpResponseMessage> PostConXsrfAsync(this HttpClient cliente, string url, object cuerpo, string token)
    {
        var mensaje = new HttpRequestMessage(HttpMethod.Post, url) { Content = JsonContent.Create(cuerpo) };
        mensaje.Headers.Add("X-XSRF-TOKEN", token);
        return cliente.SendAsync(mensaje);
    }

    // Inicia sesión y devuelve el token XSRF nuevo (ligado al usuario).
    public static async Task<(HttpResponseMessage Respuesta, string Token)> LoginAsync(
        this HttpClient cliente, string usuario, string password)
    {
        var token = await cliente.ObtenerXsrfAsync();
        var respuesta = await cliente.PostConXsrfAsync("/api/auth/login", new { usuario, password }, token);
        return (respuesta, TokenDe(respuesta) ?? token);
    }
}
