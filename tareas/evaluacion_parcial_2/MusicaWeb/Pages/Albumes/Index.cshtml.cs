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
    public class IndexModel : PageModel
    {
        private readonly MusicaWeb.Data.AppDbContext _context;

        public IndexModel(MusicaWeb.Data.AppDbContext context)
        {
            _context = context;
        }

        public IList<Album> Album { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Album = await _context.Albumes.Include(a => a.AlbumArtistas).ThenInclude(aa => aa.Artista).OrderBy(a => a.Titulo).ToListAsync();
        }
    }
}
