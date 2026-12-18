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
    public class IndexModel : PageModel
    {
        private readonly MusicaWeb.Data.AppDbContext _context;

        public IndexModel(MusicaWeb.Data.AppDbContext context)
        {
            _context = context;
        }

        public IList<Artista> Artista { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Artista = await _context.Artistas.Include(a => a.AlbumArtistas).ThenInclude(aa => aa.Album).OrderBy(a => a.Apellido).ToListAsync();
        }
    }
}
