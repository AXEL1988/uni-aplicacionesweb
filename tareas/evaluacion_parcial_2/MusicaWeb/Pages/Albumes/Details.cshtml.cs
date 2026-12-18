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
    public class DetailsModel : PageModel
    {
        private readonly MusicaWeb.Data.AppDbContext _context;

        public DetailsModel(MusicaWeb.Data.AppDbContext context)
        {
            _context = context;
        }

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
    }
}
