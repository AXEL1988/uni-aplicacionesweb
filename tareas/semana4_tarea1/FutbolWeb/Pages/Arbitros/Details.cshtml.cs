using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FutbolWeb.Data;
using FutbolWeb.Models;

namespace FutbolWeb.Pages.Arbitros
{
    public class DetailsModel : PageModel
    {
        private readonly FutbolWeb.Data.AppDbContext _context;

        public DetailsModel(FutbolWeb.Data.AppDbContext context)
        {
            _context = context;
        }

        public Arbitro Arbitro { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var arbitro = await _context.Arbitros.FirstOrDefaultAsync(m => m.Id == id);

            if (arbitro is not null)
            {
                Arbitro = arbitro;

                return Page();
            }

            return NotFound();
        }
    }
}
