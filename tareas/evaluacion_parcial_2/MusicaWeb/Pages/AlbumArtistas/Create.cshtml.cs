using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using MusicaWeb.Data;
using MusicaWeb.Models;

namespace MusicaWeb.Pages.AlbumArtistas
{
    public class CreateModel : PageModel
    {
        private readonly MusicaWeb.Data.AppDbContext _context;

        public CreateModel(MusicaWeb.Data.AppDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            CargarListas();
            return Page();
        }

        // Llena las listas desplegables de álbumes y artistas
        private void CargarListas()
        {
            ViewData["AlbumId"] = new SelectList(_context.Albumes.OrderBy(a => a.Titulo), "AlbumId", "Titulo");
            ViewData["ArtistaId"] = new SelectList(_context.Artistas.OrderBy(a => a.Apellido), "ArtistaId", "NombreCompleto");
        }

        [BindProperty]
        public AlbumArtista AlbumArtista { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            // Un artista no puede repetirse en el mismo álbum
            if (_context.AlbumArtistas.Any(aa => aa.AlbumId == AlbumArtista.AlbumId && aa.ArtistaId == AlbumArtista.ArtistaId))
            {
                ModelState.AddModelError("AlbumArtista.ArtistaId", "Este artista ya está registrado en ese álbum.");
            }

            if (!ModelState.IsValid)
            {
                CargarListas();
                return Page();
            }

            _context.AlbumArtistas.Add(AlbumArtista);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
