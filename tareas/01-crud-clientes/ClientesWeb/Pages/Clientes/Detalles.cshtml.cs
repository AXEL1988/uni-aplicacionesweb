using ClientesWeb.Data;
using ClientesWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClientesWeb.Pages.Clientes;

// LEER: muestra todos los datos de un cliente
public class DetallesModel : PageModel
{
    private readonly AppDbContext _db;

    public DetallesModel(AppDbContext db)
    {
        _db = db;
    }

    public Cliente Cliente { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var cliente = await _db.Clientes.FindAsync(id);
        if (cliente == null)
        {
            return NotFound();
        }

        Cliente = cliente;
        return Page();
    }
}
