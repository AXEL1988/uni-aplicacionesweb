using ClientesWeb.Data;
using ClientesWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ClientesWeb.Pages.Clientes;

// CREAR: registra un cliente nuevo
public class CrearModel : PageModel
{
    private readonly AppDbContext _db;

    public CrearModel(AppDbContext db)
    {
        _db = db;
    }

    [BindProperty]
    public Cliente Cliente { get; set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        // La cédula no se puede repetir
        if (await _db.Clientes.AnyAsync(c => c.Cedula == Cliente.Cedula))
        {
            ModelState.AddModelError("Cliente.Cedula", "Ya existe un cliente con esa cédula.");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        Cliente.Id = 0; // el id lo genera la base de datos
        Cliente.FechaRegistro = DateTime.Now;

        _db.Clientes.Add(Cliente);
        await _db.SaveChangesAsync();

        TempData["Mensaje"] = "Cliente creado correctamente.";
        return RedirectToPage("Index");
    }
}
