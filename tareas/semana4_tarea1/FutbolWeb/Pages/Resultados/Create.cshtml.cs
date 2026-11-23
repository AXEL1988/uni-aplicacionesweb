using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using FutbolWeb.Data;
using FutbolWeb.Models;

namespace FutbolWeb.Pages.Resultados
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
        ViewData["ArbitroId"] = new SelectList(_context.Arbitros, "Id", "Nombre");
        ViewData["JugadorId"] = new SelectList(_context.Jugadores, "Id", "Nombre");
            return Page();
        }

        [BindProperty]
        public Resultado Resultado { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Resultados.Add(Resultado);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
