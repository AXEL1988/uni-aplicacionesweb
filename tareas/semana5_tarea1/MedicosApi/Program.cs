using MedicosApi.Controllers;
using MedicosApi.Data;
using MedicosApi.Models;
using MedicosApi.Security;
using MedicosApi.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ---------- Base de datos ----------
// La cadena de conexión NO está en el repositorio: se guarda con "dotnet user-secrets"
// o en la variable de entorno ConnectionStrings__Postgres (ver README).
var cadenaConexion = builder.Configuration.GetConnectionString("Postgres");
if (string.IsNullOrWhiteSpace(cadenaConexion))
{
    throw new InvalidOperationException(
        "Falta la cadena de conexión 'ConnectionStrings:Postgres'. Configúrela con dotnet user-secrets (ver README).");
}
builder.Services.AddDbContext<AppDbContext>(opciones => opciones.UseNpgsql(cadenaConexion));

// ---------- Servicios de la aplicación (inyección de dependencias) ----------
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<IPasswordHasher<Usuario>, PasswordHasher<Usuario>>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IMedicoService, MedicoService>();
builder.Services.AddScoped<XsrfTokenService>();
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<MemoryCacheTicketStore>();

// ---------- Autenticación con cookie de sesión ----------
builder.Services
    .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(opciones =>
    {
        opciones.Cookie.Name = AuthController.NombreCookieSesion;
        opciones.Cookie.HttpOnly = true;                          // JavaScript no puede leerla (mitiga XSS)
        opciones.Cookie.SecurePolicy = CookieSecurePolicy.Always; // solo viaja por HTTPS
        opciones.Cookie.SameSite = SameSiteMode.Strict;           // no se envía desde otros sitios (mitiga CSRF)
        opciones.ExpireTimeSpan = TimeSpan.FromMinutes(
            builder.Configuration.GetValue("Sesion:MinutosExpiracion", 20));
        opciones.SlidingExpiration = true;                        // se renueva mientras el usuario esté activo

        // Es una API: en vez de redirigir a una página de login responde 401 / 403.
        opciones.Events.OnRedirectToLogin = contexto =>
        {
            contexto.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        };
        opciones.Events.OnRedirectToAccessDenied = contexto =>
        {
            contexto.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        };
    });

// La sesión se guarda en el servidor; la cookie solo lleva el ID (ver MemoryCacheTicketStore).
builder.Services
    .AddOptions<CookieAuthenticationOptions>(CookieAuthenticationDefaults.AuthenticationScheme)
    .Configure<MemoryCacheTicketStore>((opciones, store) => opciones.SessionStore = store);

// Por defecto TODO requiere sesión; lo público se marca con [AllowAnonymous].
builder.Services.AddAuthorizationBuilder()
    .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

// ---------- Protección CSRF / XSRF ----------
builder.Services.AddAntiforgery(opciones =>
{
    opciones.HeaderName = XsrfTokenService.NombreCabecera;
    opciones.Cookie.Name = "MedicosApp.Antiforgery";
    opciones.Cookie.HttpOnly = true;
    opciones.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    opciones.Cookie.SameSite = SameSiteMode.Strict;
});

// Los controllers validan el token XSRF en todo POST/PUT/PATCH/DELETE (ver ValidarXsrfFilter).
builder.Services.AddControllers(opciones => opciones.Filters.Add<ValidarXsrfFilter>());

// Errores en formato estándar ProblemDetails (JSON) con su código HTTP.
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();   // 500 en JSON sin mostrar detalles internos
app.UseStatusCodePages();    // cuerpo JSON también para 401 / 403 / 404
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();

// Necesario para las pruebas de integración (WebApplicationFactory<Program>).
public partial class Program;
