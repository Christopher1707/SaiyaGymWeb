using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using SaiyaGymWeb.Models;

namespace SaiyaGymWeb.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class MaquinasController : Controller
    {
        private readonly ApplicationDbContext _context;

        public MaquinasController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Acción para listar las máquinas
        public async Task<IActionResult> Index()
        {
            var listaMaquinas = await _context.Maquinas.ToListAsync();
            return View(listaMaquinas);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var maquina = await _context.Maquinas.FirstOrDefaultAsync(m => m.MaquinaId == id);
            if (maquina == null) return NotFound();
            return View(maquina);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MaquinaId,Nombre,Descripcion,ImagenUrl,Estado,MostrarEnHome")] Maquina maquina)
        {
            if (ModelState.IsValid)
            {
                _context.Add(maquina);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(maquina);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var maquina = await _context.Maquinas.FindAsync(id);
            if (maquina == null) return NotFound();
            return View(maquina);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MaquinaId,Nombre,Descripcion,ImagenUrl,Estado,MostrarEnHome")] Maquina maquina)
        {
            if (id != maquina.MaquinaId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(maquina);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MaquinaExists(maquina.MaquinaId)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(maquina);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var maquina = await _context.Maquinas.FirstOrDefaultAsync(m => m.MaquinaId == id);
            if (maquina == null) return NotFound();
            return View(maquina);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var maquina = await _context.Maquinas.FindAsync(id);
            if (maquina != null)
            {
                _context.Maquinas.Remove(maquina);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool MaquinaExists(int id)
        {
            return _context.Maquinas.Any(e => e.MaquinaId == id);
        }
    }
}