using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using SaiyaGymWeb.Models;

namespace SaiyaGymWeb.Controllers
{
    [Authorize(Roles = "Cliente,Administrador")]
    public class ClientePerfilController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ClientePerfilController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> MiPerfil()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Forbid();

            if (User.IsInRole("Administrador"))
            {
                // Los administradores pueden escoger ver cualquier perfil; redirigir a lista
                return RedirectToAction("Index", "Clientes");
            }

            if (int.TryParse(userId, out var clienteId))
            {
                var cliente = await _context.Clientes.FirstOrDefaultAsync(c => c.ClienteId == clienteId);
                if (cliente == null) return NotFound();
                return View(cliente);
            }

            return Forbid();
        }
    }
}
