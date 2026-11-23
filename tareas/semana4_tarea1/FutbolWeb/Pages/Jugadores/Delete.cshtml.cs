using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FutbolWeb.Data;
using FutbolWeb.Models;

namespace FutbolWeb.Pages.Jugadores
{
    public class DeleteModel : PageModel
    {
        private readonly FutbolWeb.Data.AppDbContext _context;

        public DeleteModel(FutbolWeb.Data.AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Jugador Jugador { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var jugador = await _context.Jugadores.FirstOrDefaultAsync(m => m.Id == id);

            if (jugador is not null)
            {
                Jugador = jugador;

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

            var jugador = await _context.Jugadores.FindAsync(id);
            if (jugador != null)
            {
                Jugador = jugador;
                _context.Jugadores.Remove(Jugador);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
