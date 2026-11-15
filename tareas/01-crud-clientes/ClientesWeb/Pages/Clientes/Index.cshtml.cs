using ClientesWeb.Data;
using ClientesWeb.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ClientesWeb.Pages.Clientes;

// LEER: lista todos los clientes
public class IndexModel : PageModel
{
    private readonly AppDbContext _db;

    public IndexModel(AppDbContext db)
    {
        _db = db;
    }

    public List<Cliente> Clientes { get; set; } = new();

    public async Task OnGetAsync()
    {
        Clientes = await _db.Clientes
            .OrderBy(c => c.Apellidos)
            .ThenBy(c => c.Nombres)
            .ToListAsync();
    }
}
