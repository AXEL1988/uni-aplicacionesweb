using Microsoft.AspNetCore.Antiforgery;

namespace MedicosApi.Security;

// Protección CSRF/XSRF con el patrón que usa Angular:
//   1. El servidor deja el token en la cookie "XSRF-TOKEN" (legible por JavaScript).
//   2. HttpClient de Angular la lee y la reenvía en la cabecera "X-XSRF-TOKEN" en cada POST/PUT/DELETE.
//   3. El filtro ValidarXsrfFilter rechaza (400) cualquier petición que no la traiga.
// Un sitio malicioso no puede leer esa cookie, así que no puede falsificar la cabecera.
public class XsrfTokenService
{
    public const string NombreCookie = "XSRF-TOKEN";
    public const string NombreCabecera = "X-XSRF-TOKEN";

    private readonly IAntiforgery _antiforgery;

    public XsrfTokenService(IAntiforgery antiforgery)
    {
        _antiforgery = antiforgery;
    }

    // El token queda ligado al usuario actual, por eso se vuelve a emitir tras el login y el logout.
    public void Emitir(HttpContext contexto)
    {
        var tokens = _antiforgery.GetAndStoreTokens(contexto);
        contexto.Response.Cookies.Append(NombreCookie, tokens.RequestToken!, new CookieOptions
        {
            HttpOnly = false,              // Angular necesita leerla
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Path = "/"
        });
    }
}
