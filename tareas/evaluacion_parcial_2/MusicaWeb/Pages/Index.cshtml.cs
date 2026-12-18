using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using MusicaWeb.Data;

namespace MusicaWeb.Pages;

// Página de inicio: muestra cuántos registros hay en cada tabla.
public class IndexModel : PageModel
{
    private readonly AppDbContext _context;

    public IndexModel(AppDbContext context)
    {
        _context = context;
    }

    public int TotalAlbumes { get; set; }
    public int TotalArtistas { get; set; }
    public int TotalRelaciones { get; set; }

    public async Task OnGetAsync()
    {
        TotalAlbumes = await _context.Albumes.CountAsync();
        TotalArtistas = await _context.Artistas.CountAsync();
        TotalRelaciones = await _context.AlbumArtistas.CountAsync();
    }
}
