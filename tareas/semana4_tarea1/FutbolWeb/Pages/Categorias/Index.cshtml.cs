using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using FutbolWeb.Data;
using FutbolWeb.Models;

namespace FutbolWeb.Pages.Categorias
{
    public class IndexModel : PageModel
    {
        private readonly FutbolWeb.Data.AppDbContext _context;

        public IndexModel(FutbolWeb.Data.AppDbContext context)
        {
            _context = context;
        }

        public IList<Categoria> Categoria { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Categoria = await _context.Categorias
                .Include(c => c.Campeonato).ToListAsync();
        }
    }
}
