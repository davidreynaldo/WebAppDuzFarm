using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using AppLogin.Data;
using AppLogin.Models;

namespace AppLogin.Controllers
{
    public class IndexModel : PageModel
    {
        private readonly AppLogin.Data.AppDBContext _context;

        public IndexModel(AppLogin.Data.AppDBContext context)
        {
            _context = context;
        }

        public IList<Medicamento> Medicamento { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Medicamento = await _context.Medicamentos.ToListAsync();
        }
    }
}
