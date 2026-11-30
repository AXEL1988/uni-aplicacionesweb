using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace MedicosApi.Security;

// Filtro global: toda petición que modifica datos (POST, PUT, PATCH, DELETE) debe traer
// la cabecera X-XSRF-TOKEN con el token correcto. Si no, responde 400.
public class ValidarXsrfFilter : IAsyncAuthorizationFilter
{
    private static readonly string[] MetodosSeguros = ["GET", "HEAD", "OPTIONS", "TRACE"];

    private readonly IAntiforgery _antiforgery;

    public ValidarXsrfFilter(IAntiforgery antiforgery)
    {
        _antiforgery = antiforgery;
    }

    public async Task OnAuthorizationAsync(AuthorizationFilterContext contexto)
    {
        if (MetodosSeguros.Contains(contexto.HttpContext.Request.Method))
        {
            return;
        }

        try
        {
            await _antiforgery.ValidateRequestAsync(contexto.HttpContext);
        }
        catch (AntiforgeryValidationException)
        {
            contexto.Result = new BadRequestObjectResult(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Token XSRF inválido o ausente.",
                Detail = "Recargue la página e intente de nuevo."
            });
        }
    }
}
