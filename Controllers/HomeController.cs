using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SaiyaGymWeb.Models;

namespace SaiyaGymWeb.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var vm = new HomeIndexViewModel();
            try
            {
                vm.Maquinas = await _context.Maquinas.Where(m => m.MostrarEnHome).ToListAsync();
                vm.Productos = await _context.Productos.Where(p => p.MostrarEnHome).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading Home data from database");
                // Fallback: empty lists so the landing page still renders
                vm.Maquinas = new List<Maquina>();
                vm.Productos = new List<Producto>();
                TempData["DbError"] = "No se pudo cargar información desde la base de datos.";
            }

            return View(vm);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
