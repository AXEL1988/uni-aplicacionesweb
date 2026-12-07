using MedicosApi.Data;
using MedicosApi.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace MedicosApi.Services;

public enum ResultadoLogin
{
    Exito,
    CredencialesInvalidas,
    Bloqueado
}

public record RespuestaLogin(ResultadoLogin Resultado, Usuario? Usuario = null, DateTime? BloqueadoHasta = null);

public interface IAuthService
{
    Task<RespuestaLogin> ValidarCredencialesAsync(string nombreUsuario, string password);
}

// Valida usuario y contraseña y controla los reintentos:
// después de MaxIntentos fallidos la cuenta queda bloqueada durante TiempoBloqueo.
public class AuthService : IAuthService
{
    public const int MaxIntentos = 5;
    public static readonly TimeSpan TiempoBloqueo = TimeSpan.FromMinutes(5);

    private readonly AppDbContext _db;
    private readonly IPasswordHasher<Usuario> _hasher;
    private readonly TimeProvider _reloj;

    public AuthService(AppDbContext db, IPasswordHasher<Usuario> hasher, TimeProvider reloj)
    {
        _db = db;
        _hasher = hasher;
        _reloj = reloj;
    }

    public async Task<RespuestaLogin> ValidarCredencialesAsync(string nombreUsuario, string password)
    {
        var ahora = _reloj.GetUtcNow().UtcDateTime;
        var usuario = await _db.Usuarios
            .FirstOrDefaultAsync(u => u.NombreUsuario == nombreUsuario.Trim().ToLower());

        if (usuario is null)
        {
            // Mismo mensaje que con contraseña incorrecta para no revelar qué usuarios existen.
            return new RespuestaLogin(ResultadoLogin.CredencialesInvalidas);
        }

        if (usuario.BloqueadoHasta is { } hasta && hasta > ahora)
        {
            return new RespuestaLogin(ResultadoLogin.Bloqueado, BloqueadoHasta: hasta);
        }

        var verificacion = _hasher.VerifyHashedPassword(usuario, usuario.PasswordHash, password);
        if (verificacion == PasswordVerificationResult.Failed)
        {
            usuario.IntentosFallidos++;
            if (usuario.IntentosFallidos >= MaxIntentos)
            {
                usuario.IntentosFallidos = 0;
                usuario.BloqueadoHasta = ahora.Add(TiempoBloqueo);
                await _db.SaveChangesAsync();
                return new RespuestaLogin(ResultadoLogin.Bloqueado, BloqueadoHasta: usuario.BloqueadoHasta);
            }
            await _db.SaveChangesAsync();
            return new RespuestaLogin(ResultadoLogin.CredencialesInvalidas);
        }

        // Login correcto: se reinicia el contador de intentos.
        usuario.IntentosFallidos = 0;
        usuario.BloqueadoHasta = null;
        await _db.SaveChangesAsync();
        return new RespuestaLogin(ResultadoLogin.Exito, usuario);
    }
}
