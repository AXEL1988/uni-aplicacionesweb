using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FutbolWeb.Data;
using FutbolWeb.Models;

namespace FutbolWeb.Pages.Campeonatos
{
    public class DeleteModel : PageModel
    {
        private readonly FutbolWeb.Data.AppDbContext _context;

        public DeleteModel(FutbolWeb.Data.AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Campeonato Campeonato { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var campeonato = await _context.Campeonatos.FirstOrDefaultAsync(m => m.Id == id);

            if (campeonato is not null)
            {
                Campeonato = campeonato;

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

            var campeonato = await _context.Campeonatos.FindAsync(id);
            if (campeonato != null)
            {
                Campeonato = campeonato;
                _context.Campeonatos.Remove(Campeonato);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
