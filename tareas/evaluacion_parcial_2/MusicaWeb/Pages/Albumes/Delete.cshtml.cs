using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MusicaWeb.Data;
using MusicaWeb.Models;

namespace MusicaWeb.Pages.Albumes
{
    public class DeleteModel : PageModel
    {
        private readonly MusicaWeb.Data.AppDbContext _context;

        public DeleteModel(MusicaWeb.Data.AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Album Album { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var album = await _context.Albumes.Include(a => a.AlbumArtistas).ThenInclude(aa => aa.Artista).FirstOrDefaultAsync(m => m.AlbumId == id);

            if (album is not null)
            {
                Album = album;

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

            var album = await _context.Albumes.FindAsync(id);
            if (album != null)
            {
                Album = album;
                _context.Albumes.Remove(Album);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
