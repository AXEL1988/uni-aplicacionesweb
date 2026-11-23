using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using FutbolWeb.Data;
using FutbolWeb.Models;

namespace FutbolWeb.Pages.Campeonatos
{
    public class CreateModel : PageModel
    {
        private readonly FutbolWeb.Data.AppDbContext _context;

        public CreateModel(FutbolWeb.Data.AppDbContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Campeonato Campeonato { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Campeonatos.Add(Campeonato);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
