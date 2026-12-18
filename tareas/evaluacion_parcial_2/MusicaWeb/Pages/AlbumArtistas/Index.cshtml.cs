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
    public class IndexModel : PageModel
    {
        private readonly MusicaWeb.Data.AppDbContext _context;

        public IndexModel(MusicaWeb.Data.AppDbContext context)
        {
            _context = context;
        }

        public IList<AlbumArtista> AlbumArtista { get;set; } = default!;

        public async Task OnGetAsync()
        {
            AlbumArtista = await _context.AlbumArtistas
                .Include(a => a.Album)
                .Include(a => a.Artista).ToListAsync();
        }
    }
}
