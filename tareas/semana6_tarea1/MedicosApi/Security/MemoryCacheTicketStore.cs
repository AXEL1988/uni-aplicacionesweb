using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.Caching.Memory;

namespace MedicosApi.Security;

// Guarda la sesión en el servidor. La cookie "MedicosApp.Sesion" solo lleva un ID de sesión
// aleatorio (cifrado); los datos del usuario se quedan aquí.
// Ventajas:
//   - Cada login genera un ID nuevo (regeneración de sesión: evita fijación de sesión).
//   - El logout borra la sesión del servidor, así que una cookie copiada deja de servir.
//   - Cuando la sesión expira, se elimina sola de la memoria.
public class MemoryCacheTicketStore : ITicketStore
{
    private const string Prefijo = "sesion-";
    private readonly IMemoryCache _cache;

    public MemoryCacheTicketStore(IMemoryCache cache)
    {
        _cache = cache;
    }

    public Task<string> StoreAsync(AuthenticationTicket ticket)
    {
        var id = Prefijo + Guid.NewGuid().ToString("N");
        Guardar(id, ticket);
        return Task.FromResult(id);
    }

    public Task RenewAsync(string key, AuthenticationTicket ticket)
    {
        Guardar(key, ticket);
        return Task.CompletedTask;
    }

    public Task<AuthenticationTicket?> RetrieveAsync(string key)
    {
        _cache.TryGetValue(key, out AuthenticationTicket? ticket);
        return Task.FromResult(ticket);
    }

    public Task RemoveAsync(string key)
    {
        _cache.Remove(key);
        return Task.CompletedTask;
    }

    private void Guardar(string key, AuthenticationTicket ticket)
    {
        var opciones = new MemoryCacheEntryOptions();
        if (ticket.Properties.ExpiresUtc is { } expira)
        {
            opciones.SetAbsoluteExpiration(expira);
        }
        _cache.Set(key, ticket, opciones);
    }
}
