using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using SaiyaGymWeb.Models;

namespace SaiyaGymWeb.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class ProductosController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ProductosController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                return View(await _context.Productos.ToListAsync());
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading productos: {ex}");
                TempData["DbError"] = "No se pudo cargar la lista de productos desde la base de datos.";
                return View(new List<SaiyaGymWeb.Models.Producto>());
            }
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Producto producto, IFormFile imagen)
        {
            if (imagen != null && imagen.Length > 0)
            {
                var folder = Path.Combine(_env.WebRootPath, "images", "suplementos");
                Directory.CreateDirectory(folder);
                var fileName = Path.GetRandomFileName() + Path.GetExtension(imagen.FileName);
                var filePath = Path.Combine(folder, fileName);
                using var stream = System.IO.File.Create(filePath);
                await imagen.CopyToAsync(stream);
                producto.ImagenUrl = $"/images/suplementos/{fileName}";
            }

            if (ModelState.IsValid)
            {
                _context.Add(producto);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(producto);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var p = await _context.Productos.FindAsync(id);
            if (p == null) return NotFound();
            return View(p);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Producto producto, IFormFile imagen)
        {
            if (id != producto.ProductoId) return NotFound();

            if (imagen != null && imagen.Length > 0)
            {
                var folder = Path.Combine(_env.WebRootPath, "images", "suplementos");
                Directory.CreateDirectory(folder);
                var fileName = Path.GetRandomFileName() + Path.GetExtension(imagen.FileName);
                var filePath = Path.Combine(folder, fileName);
                using var stream = System.IO.File.Create(filePath);
                await imagen.CopyToAsync(stream);
                producto.ImagenUrl = $"/images/suplementos/{fileName}";
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(producto);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Productos.Any(e => e.ProductoId == producto.ProductoId)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(producto);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var p = await _context.Productos.FirstOrDefaultAsync(x => x.ProductoId == id);
            if (p == null) return NotFound();
            return View(p);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var p = await _context.Productos.FindAsync(id);
            if (p != null)
            {
                _context.Productos.Remove(p);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // API to register a sale (HU5/HU12)
        [HttpPost]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> RegistrarVenta(int id, int cantidad)
        {
            var p = await _context.Productos.FindAsync(id);
            if (p == null) return NotFound();
            if (cantidad <= 0) return BadRequest();

            p.Stock -= cantidad;
            if (p.Stock < 0) p.Stock = 0;

            await _context.SaveChangesAsync();

            return Ok(new { p.Stock });
        }
    }
}
