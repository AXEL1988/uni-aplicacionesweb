using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MusicaWeb.Data;
using MusicaWeb.Models;

namespace MusicaWeb.Pages.AlbumArtistas
{
    public class DetailsModel : PageModel
    {
        private readonly MusicaWeb.Data.AppDbContext _context;

        public DetailsModel(MusicaWeb.Data.AppDbContext context)
        {
            _context = context;
        }

        public AlbumArtista AlbumArtista { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var albumartista = await _context.AlbumArtistas.Include(a => a.Album).Include(a => a.Artista).FirstOrDefaultAsync(m => m.AlbumArtistaId == id);

            if (albumartista is not null)
            {
                AlbumArtista = albumartista;

                return Page();
            }

            return NotFound();
        }
    }
}
