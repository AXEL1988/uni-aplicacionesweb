using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FutbolWeb.Data;
using FutbolWeb.Models;

namespace FutbolWeb.Pages.Resultados
{
    public class DeleteModel : PageModel
    {
        private readonly FutbolWeb.Data.AppDbContext _context;

        public DeleteModel(FutbolWeb.Data.AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Resultado Resultado { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var resultado = await _context.Resultados.FirstOrDefaultAsync(m => m.Id == id);

            if (resultado is not null)
            {
                Resultado = resultado;

                return Page();
            }

            return NotFound();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var resultado = await _context.Resultados.FindAsync(id);
            if (resultado != null)
            {
                Resultado = resultado;
                _context.Resultados.Remove(Resultado);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
