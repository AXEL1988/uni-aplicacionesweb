using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using FutbolWeb.Data;
using FutbolWeb.Models;

namespace FutbolWeb.Pages.Jugadores
{
    public class CreateModel : PageModel
    {
        private readonly FutbolWeb.Data.AppDbContext _context;

        public CreateModel(FutbolWeb.Data.AppDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
        ViewData["CategoriaId"] = new SelectList(_context.Categorias, "Id", "Nombre");
            return Page();
        }

        [BindProperty]
        public Jugador Jugador { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Jugadores.Add(Jugador);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
