using ClientesWeb.Data;
using ClientesWeb.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ClientesWeb.Pages.Clientes;

// ACTUALIZAR: modifica los datos de un cliente existente
public class EditarModel : PageModel
{
    private readonly AppDbContext _db;

    public EditarModel(AppDbContext db)
    {
        _db = db;
    }

    [BindProperty]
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

        // La cédula no se puede repetir en otro cliente
        if (await _db.Clientes.AnyAsync(c => c.Cedula == Cliente.Cedula && c.Id != id))
        {
            ModelState.AddModelError("Cliente.Cedula", "Ya existe otro cliente con esa cédula.");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        // Se copian solo los campos del formulario (el id y la fecha de registro no cambian)
        cliente.Cedula = Cliente.Cedula;
        cliente.Nombres = Cliente.Nombres;
        cliente.Apellidos = Cliente.Apellidos;
        cliente.Email = Cliente.Email;
        cliente.Telefono = Cliente.Telefono;
        cliente.Direccion = Cliente.Direccion;
        cliente.Ciudad = Cliente.Ciudad;
        cliente.FechaNacimiento = Cliente.FechaNacimiento;
        cliente.Activo = Cliente.Activo;

        await _db.SaveChangesAsync();

        TempData["Mensaje"] = "Cliente actualizado correctamente.";
        return RedirectToPage("Index");
    }
}
