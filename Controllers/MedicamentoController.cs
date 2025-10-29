using AppLogin.Data;
using AppLogin.Models;
using AppLogin.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AppLogin.Controllers
{
    public class MedicamentoController : Controller
    {
        private readonly AppDBContext _context;

        public MedicamentoController(AppDBContext context)
        {
            _context = context;
        }

        // GET: Medicamento
        public async Task<IActionResult> MedicamentoView(UsuarioVM modelo)        {

            if (modelo.Clave != modelo.ConfirmarClave)
            {
                ViewData["Mensaje"] = "Las Contraseñas no coinciden XD";
                return View();
            }
            var lista = await _context.Medicamentos.ToListAsync();
            return View(lista);
        }

        // GET: Medicamento/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            //var correoUsuario = HttpContext.Session.GetString("");
            if (id == null) return NotFound();

            var medicamento = await _context.Medicamentos
                .FirstOrDefaultAsync(m => m.IdMedicamento == id);

            if (medicamento == null) return NotFound();

            return View(medicamento);
        }

        // GET: Medicamento/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Medicamento/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Medicamento medicamento)
        {
            if (ModelState.IsValid)
            {
                _context.Add(medicamento);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(medicamento);
        }

        // GET: Medicamento/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var medicamento = await _context.Medicamentos.FindAsync(id);
            if (medicamento == null) return NotFound();

            return View(medicamento);
        }

        // POST: Medicamento/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Medicamento medicamento)
        {
            if (id != medicamento.IdMedicamento) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(medicamento);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Medicamentos.Any(e => e.IdMedicamento == id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(medicamento);
        }

        // GET: Medicamento/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var medicamento = await _context.Medicamentos
                .FirstOrDefaultAsync(m => m.IdMedicamento == id);

            if (medicamento == null) return NotFound();

            return View(medicamento);
        }

        // POST: Medicamento/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var medicamento = await _context.Medicamentos.FindAsync(id);
            _context.Medicamentos.Remove(medicamento);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
