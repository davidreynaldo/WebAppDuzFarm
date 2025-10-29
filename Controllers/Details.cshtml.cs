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
    public class DetailsModel : PageModel
    {
        private readonly AppLogin.Data.AppDBContext _context;

        public DetailsModel(AppLogin.Data.AppDBContext context)
        {
            _context = context;
        }

        public Medicamento Medicamento { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var medicamento = await _context.Medicamentos.FirstOrDefaultAsync(m => m.IdMedicamento == id);
            if (medicamento == null)
            {
                return NotFound();
            }
            else
            {
                Medicamento = medicamento;
            }
            return Page();
        }
    }
}
