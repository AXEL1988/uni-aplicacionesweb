using System.Security.Claims;
using MedicosApi.Dtos;
using MedicosApi.Security;
using MedicosApi.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MedicosApi.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    public const string NombreCookieSesion = "MedicosApp.Sesion";

    private readonly IAuthService _authService;
    private readonly XsrfTokenService _xsrf;

    public AuthController(IAuthService authService, XsrfTokenService xsrf)
    {
        _authService = authService;
        _xsrf = xsrf;
    }

    // GET /api/auth/xsrf -> 204. Angular la llama al arrancar para recibir la cookie XSRF-TOKEN.
    [HttpGet("xsrf")]
    [AllowAnonymous]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public IActionResult Xsrf()
    {
        _xsrf.Emitir(HttpContext);
        return NoContent();
    }

    // POST /api/auth/login -> 200 con el usuario | 400 datos inválidos | 401 credenciales | 429 bloqueado
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType<UsuarioDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<LoginErrorDto>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<LoginErrorDto>(StatusCodes.Status429TooManyRequests)]
    public async Task<IActionResult> Login(LoginRequest datos)
    {
        var respuesta = await _authService.ValidarCredencialesAsync(datos.Usuario, datos.Password);

        if (respuesta.Resultado == ResultadoLogin.Bloqueado)
        {
            var segundos = (int)Math.Ceiling((respuesta.BloqueadoHasta!.Value - DateTime.UtcNow).TotalSeconds);
            Response.Headers.RetryAfter = Math.Max(segundos, 1).ToString();
            return StatusCode(StatusCodes.Status429TooManyRequests, new LoginErrorDto(
                $"Demasiados intentos fallidos. La cuenta está bloqueada por {AuthService.TiempoBloqueo.TotalMinutes} minutos.",
                respuesta.BloqueadoHasta));
        }

        if (respuesta.Resultado == ResultadoLogin.CredencialesInvalidas)
        {
            return Unauthorized(new LoginErrorDto("Usuario o contraseña incorrectos."));
        }

        var usuario = respuesta.Usuario!;

        // Regeneración de sesión: se elimina cualquier sesión anterior y se crea una nueva
        // (nuevo ID en el servidor y nueva cookie), así nadie puede fijar una sesión de antemano.
        if (Request.Cookies.ContainsKey(NombreCookieSesion))
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new(ClaimTypes.Name, usuario.NombreUsuario),
            new(ClaimTypes.GivenName, usuario.NombreCompleto),
            new(ClaimTypes.Role, usuario.Rol)
        };
        var principal = new ClaimsPrincipal(
            new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme));

        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal,
            new AuthenticationProperties { IsPersistent = false });

        // El token XSRF queda ligado al usuario: se emite uno nuevo para la sesión recién creada.
        HttpContext.User = principal;
        _xsrf.Emitir(HttpContext);

        return Ok(new UsuarioDto(usuario.NombreUsuario, usuario.NombreCompleto, usuario.Rol));
    }

    // POST /api/auth/logout -> 204. Borra la sesión del servidor y las cookies.
    [HttpPost("logout")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

        // Nuevo token XSRF para el visitante anónimo (por si vuelve a iniciar sesión).
        HttpContext.User = new ClaimsPrincipal(new ClaimsIdentity());
        _xsrf.Emitir(HttpContext);

        return NoContent();
    }

    // GET /api/auth/sesion -> 200 con el usuario | 401 si no hay sesión o expiró.
    [HttpGet("sesion")]
    [ProducesResponseType<UsuarioDto>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<UsuarioDto> Sesion() =>
        new UsuarioDto(
            User.FindFirstValue(ClaimTypes.Name)!,
            User.FindFirstValue(ClaimTypes.GivenName)!,
            User.FindFirstValue(ClaimTypes.Role)!);
}
