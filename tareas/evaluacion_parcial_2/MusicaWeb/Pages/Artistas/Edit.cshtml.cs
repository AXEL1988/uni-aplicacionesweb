using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MusicaWeb.Data;
using MusicaWeb.Models;

namespace MusicaWeb.Pages.Artistas
{
    public class EditModel : PageModel
    {
        private readonly MusicaWeb.Data.AppDbContext _context;

        public EditModel(MusicaWeb.Data.AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Artista Artista { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var artista =  await _context.Artistas.FirstOrDefaultAsync(m => m.ArtistaId == id);
            if (artista == null)
            {
                return NotFound();
            }
            Artista = artista;
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(Artista).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ArtistaExists(Artista.ArtistaId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool ArtistaExists(int id)
        {
            return _context.Artistas.Any(e => e.ArtistaId == id);
        }
    }
}
