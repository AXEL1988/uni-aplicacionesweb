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

namespace MusicaWeb.Pages.AlbumArtistas
{
    public class EditModel : PageModel
    {
        private readonly MusicaWeb.Data.AppDbContext _context;

        public EditModel(MusicaWeb.Data.AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public AlbumArtista AlbumArtista { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var albumartista =  await _context.AlbumArtistas.FirstOrDefaultAsync(m => m.AlbumArtistaId == id);
            if (albumartista == null)
            {
                return NotFound();
            }
            AlbumArtista = albumartista;
            CargarListas();
            return Page();
        }

        // Llena las listas desplegables de álbumes y artistas
        private void CargarListas()
        {
            ViewData["AlbumId"] = new SelectList(_context.Albumes.OrderBy(a => a.Titulo), "AlbumId", "Titulo");
            ViewData["ArtistaId"] = new SelectList(_context.Artistas.OrderBy(a => a.Apellido), "ArtistaId", "NombreCompleto");
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            // Un artista no puede repetirse en el mismo álbum
            if (_context.AlbumArtistas.Any(aa => aa.AlbumArtistaId != AlbumArtista.AlbumArtistaId
                                              && aa.AlbumId == AlbumArtista.AlbumId && aa.ArtistaId == AlbumArtista.ArtistaId))
            {
                ModelState.AddModelError("AlbumArtista.ArtistaId", "Este artista ya está registrado en ese álbum.");
            }

            if (!ModelState.IsValid)
            {
                CargarListas();
                return Page();
            }

            _context.Attach(AlbumArtista).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AlbumArtistaExists(AlbumArtista.AlbumArtistaId))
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

        private bool AlbumArtistaExists(int id)
        {
            return _context.AlbumArtistas.Any(e => e.AlbumArtistaId == id);
        }
    }
}
