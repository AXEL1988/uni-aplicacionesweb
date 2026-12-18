using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MusicaWeb.Data;
using MusicaWeb.Models;

namespace MusicaWeb.Pages.Artistas
{
    public class DeleteModel : PageModel
    {
        private readonly MusicaWeb.Data.AppDbContext _context;

        public DeleteModel(MusicaWeb.Data.AppDbContext context)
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

            var artista = await _context.Artistas.Include(a => a.AlbumArtistas).ThenInclude(aa => aa.Album).FirstOrDefaultAsync(m => m.ArtistaId == id);

            if (artista is not null)
            {
                Artista = artista;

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

            var artista = await _context.Artistas.FindAsync(id);
            if (artista != null)
            {
                Artista = artista;
                _context.Artistas.Remove(Artista);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
