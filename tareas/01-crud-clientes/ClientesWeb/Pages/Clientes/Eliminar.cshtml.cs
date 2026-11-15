using ClientesWeb.Data;
using ClientesWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ClientesWeb.Pages.Clientes;

// ELIMINAR: pide confirmación y borra el cliente
public class EliminarModel : PageModel
{
    private readonly AppDbContext _db;

    public EliminarModel(AppDbContext db)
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

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var cliente = await _db.Clientes.FindAsync(id);
        if (cliente == null)
        {
            return NotFound();
        }

        _db.Clientes.Remove(cliente);
        await _db.SaveChangesAsync();

        TempData["Mensaje"] = "Cliente eliminado correctamente.";
        return RedirectToPage("Index");
    }
}
