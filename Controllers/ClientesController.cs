using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using SaiyaGymWeb.Models;

namespace SaiyaGymWeb.Controllers
{
    [Authorize(Roles = "Administrador")]
    public class ClientesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ClientesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                // Use mapped names via EF; include related entities
                var clientes = await _context.Clientes
                    .Include(c => c.Entrenador)
                    .Include(c => c.Rol)
                    .Include(c => c.Inscripciones)
                    .ToListAsync();
                return View(clientes);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading clientes: {ex}");
                TempData["DbError"] = "No se pudo cargar la lista de clientes desde la base de datos.";
                return View(new List<SaiyaGymWeb.Models.Cliente>());
            }
        }

        public async Task<IActionResult> Create()
        {
            var vm = new ClienteCreateViewModel
            {
                FechaInicio = DateTime.Today,
            };

            try
            {
                var miembrosias = (await _context.Membresias.ToListAsync())
                    .Select(m => new { m.MembresiaId, Texto = m.NombrePlan + " - S/ " + m.Precio.ToString("F2") })
                    .ToList();
                ViewBag.MembresiaId = new SelectList(miembrosias, "MembresiaId", "Texto");

                // Load entrenadores safely; Entrenador.Usuario/Password are NotMapped so EF won't query those columns
                var entrenadores = (await _context.Entrenadores
                    .Select(e => new { e.EntrenadorId, e.Nombre })
                    .ToListAsync())
                    .Select(e => new { e.EntrenadorId, Texto = e.Nombre })
                    .ToList();
                ViewBag.EntrenadorId = new SelectList(entrenadores, "EntrenadorId", "Texto");

                var metodos = (await _context.MetodosPago.ToListAsync())
                    .Select(mp => new { mp.MetodoPagoId, Texto = mp.NombreMetodo })
                    .ToList();
                ViewBag.MetodoPagoId = new SelectList(metodos, "MetodoPagoId", "Texto");

                ViewBag.RolId = new SelectList(await _context.Roles.ToListAsync(), "RolId", "NombreRol");
                vm.Membresias = await _context.Membresias.ToListAsync();
                vm.Entrenadores = await _context.Entrenadores.ToListAsync();
                vm.MetodosPago = await _context.MetodosPago.ToListAsync();

                return View(vm);
            }
            catch (Exception ex)
            {
                // Log and return friendly view with empty lists
                System.Diagnostics.Debug.WriteLine($"Error loading create data: {ex}");
                ViewBag.MembresiaId = new SelectList(new List<object>());
                ViewBag.EntrenadorId = new SelectList(new List<object>());
                ViewBag.MetodoPagoId = new SelectList(new List<object>());
                vm.Membresias = new List<Membresia>();
                vm.Entrenadores = new List<Entrenador>();
                vm.MetodosPago = new List<MetodoPago>();
                TempData["DbError"] = "No se pudo cargar datos auxiliares para crear cliente.";
                return View(vm);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ClienteCreateViewModel vm)
        {
            // Normalize flags
            vm.DeseaPersonalizado = vm.DeseaPersonalizado || vm.TienePersonalizado;

            // If personalizado not selected, ensure EntrenadorId null and remove modelstate entry
            if (!vm.TienePersonalizado)
            {
                vm.EntrenadorId = null;
                if (ModelState.ContainsKey("EntrenadorId")) ModelState.Remove("EntrenadorId");
            }

            // Validations
            if (vm.MembresiaId == 0)
            {
                ModelState.AddModelError("MembresiaId", "Debe seleccionar una membresía.");
            }

            if (vm.TienePersonalizado && !vm.EntrenadorId.HasValue)
            {
                ModelState.AddModelError("EntrenadorId", "Debe seleccionar un entrenador si añade entrenamiento personalizado.");
            }

            if (!ModelState.IsValid)
            {
                // Repopulate lists before returning view (with Texto including price)
                var miembrosias = (await _context.Membresias.ToListAsync())
                    .Select(m => new { m.MembresiaId, Texto = m.NombrePlan + " - S/ " + m.Precio.ToString("F2") })
                    .ToList();
                ViewBag.MembresiaId = new SelectList(miembrosias, "MembresiaId", "Texto", vm.MembresiaId);

                var entrenadores = (await _context.Entrenadores.ToListAsync())
                    .Select(e => new { e.EntrenadorId, Texto = e.Nombre })
                    .ToList();
                ViewBag.EntrenadorId = new SelectList(entrenadores, "EntrenadorId", "Texto", vm.EntrenadorId);

                var metodos = (await _context.MetodosPago.ToListAsync())
                    .Select(mp => new { mp.MetodoPagoId, Texto = mp.NombreMetodo })
                    .ToList();
                ViewBag.MetodoPagoId = new SelectList(metodos, "MetodoPagoId", "Texto", vm.MetodoPagoId);

                ViewBag.RolId = new SelectList(await _context.Roles.ToListAsync(), "RolId", "NombreRol");

                vm.Membresias = await _context.Membresias.ToListAsync();
                vm.Entrenadores = await _context.Entrenadores.ToListAsync();
                vm.MetodosPago = await _context.MetodosPago.ToListAsync();

                return View(vm);
            }

            // Wrap DB work in try/catch to show friendly errors and avoid throwing
            try
            {
                // Asignar rol Cliente por defecto si no existe
                var rolCliente = await _context.Roles.FirstOrDefaultAsync(r => r.NombreRol == "Cliente");
                if (rolCliente == null)
                {
                    rolCliente = new Rol { NombreRol = "Cliente" };
                    _context.Roles.Add(rolCliente);
                    await _context.SaveChangesAsync();
                }

                using var transaction = await _context.Database.BeginTransactionAsync();

                var cliente = new Cliente
                {
                    Usuario = vm.Usuario,
                    Password = vm.Password,
                    Nombres = vm.Nombres,
                    Apellidos = vm.Apellidos,
                    Telefono = vm.Telefono,
                    FechaRegistro = DateTime.Now,
                    RolId = rolCliente.RolId,
                    EntrenadorId = vm.TienePersonalizado ? vm.EntrenadorId : null
                };

                _context.Clientes.Add(cliente);
                await _context.SaveChangesAsync();

                var membresia = await _context.Membresias.FindAsync(vm.MembresiaId);
                if (membresia == null) throw new Exception("Membresía no encontrada.");

                // Special case: "Clase libre" -> 1 day membership
                var nombre = (membresia.NombrePlan ?? string.Empty).ToLower();
                DateTime fechaFin;
                if (nombre.Contains("clase libre"))
                {
                    fechaFin = vm.FechaInicio.AddDays(1);
                }
                else
                {
                    int meses = 0;
                    if (nombre.Contains("mensual")) meses = 1;
                    else if (nombre.Contains("trimestral") || nombre.Contains("3")) meses = 3;
                    else if (nombre.Contains("anual") || nombre.Contains("anuales") || nombre.Contains("12")) meses = 12;
                    else meses = Math.Max(1, membresia.DuracionDias / 30);

                    fechaFin = vm.FechaInicio.AddMonths(meses);
                }

                var inscripcion = new Inscripcion
                {
                    ClienteId = cliente.ClienteId,
                    MembresiaId = membresia.MembresiaId,
                    FechaInicio = vm.FechaInicio,
                    FechaFin = fechaFin,
                };

                _context.Inscripciones.Add(inscripcion);
                await _context.SaveChangesAsync();

                var expectedExtra = vm.TienePersonalizado ? 80m : 0m;
                var expectedTotal = membresia.Precio + expectedExtra;
                decimal montoTotalToSave = vm.MontoTotal > 0 ? vm.MontoTotal : expectedTotal;

                if (Math.Abs(montoTotalToSave - expectedTotal) > 0.01m)
                {
                    System.Diagnostics.Debug.WriteLine($"MontoTotal mismatch. Client: {montoTotalToSave}, Server: {expectedTotal}. Using server value.");
                    montoTotalToSave = expectedTotal;
                }

                var pago = new Pago
                {
                    InscripcionId = inscripcion.InscripcionId,
                    MetodoPagoId = vm.MetodoPagoId,
                    Monto = montoTotalToSave,
                    FechaPago = DateTime.Now
                };

                _context.Pagos.Add(pago);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                // Log error and return view with friendly message
                System.Diagnostics.Debug.WriteLine($"Error creating cliente: {ex}");
                ModelState.AddModelError(string.Empty, "Ocurrió un error al crear el cliente. Revisa los datos e intenta de nuevo.");

                // Repopulate selects before returning view
                var miembrosias = (await _context.Membresias.ToListAsync())
                    .Select(m => new { m.MembresiaId, Texto = m.NombrePlan + " - S/ " + m.Precio.ToString("F2") })
                    .ToList();
                ViewBag.MembresiaId = new SelectList(miembrosias, "MembresiaId", "Texto", vm.MembresiaId);

                var entrenadores = (await _context.Entrenadores.ToListAsync())
                    .Select(e => new { e.EntrenadorId, Texto = e.Nombre })
                    .ToList();
                ViewBag.EntrenadorId = new SelectList(entrenadores, "EntrenadorId", "Texto", vm.EntrenadorId);

                var metodos = (await _context.MetodosPago.ToListAsync())
                    .Select(mp => new { mp.MetodoPagoId, Texto = mp.NombreMetodo })
                    .ToList();
                ViewBag.MetodoPagoId = new SelectList(metodos, "MetodoPagoId", "Texto", vm.MetodoPagoId);

                ViewBag.RolId = new SelectList(await _context.Roles.ToListAsync(), "RolId", "NombreRol");

                vm.Membresias = await _context.Membresias.ToListAsync();
                vm.Entrenadores = await _context.Entrenadores.ToListAsync();
                vm.MetodosPago = await _context.MetodosPago.ToListAsync();

                return View(vm);
            }
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente == null) return NotFound();

            ViewBag.RolId = new SelectList(await _context.Roles.ToListAsync(), "RolId", "NombreRol", cliente.RolId);
            var entrenadores = await _context.Entrenadores.ToListAsync();
            var entrenadorList = new List<SelectListItem> { new SelectListItem("(Sin entrenador)", "") };
            entrenadorList.AddRange(entrenadores.Select(e => new SelectListItem(e.Nombre, e.EntrenadorId.ToString())));
            ViewBag.EntrenadorId = entrenadorList;

            return View(cliente);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ClienteId,Usuario,Password,Nombres,Apellidos,Telefono,EstadoCuenta,FechaRegistro,EntrenadorId,RolId")] Cliente cliente)
        {
            if (id != cliente.ClienteId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cliente);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ClienteExists(cliente.ClienteId)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewBag.RolId = new SelectList(await _context.Roles.ToListAsync(), "RolId", "NombreRol", cliente.RolId);
            var entrenadores = await _context.Entrenadores.ToListAsync();
            var entrenadorList = new List<SelectListItem> { new SelectListItem("(Sin entrenador)", "") };
            entrenadorList.AddRange(entrenadores.Select(e => new SelectListItem(e.Nombre, e.EntrenadorId.ToString())));
            ViewBag.EntrenadorId = entrenadorList;

            return View(cliente);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var cliente = await _context.Clientes.Include(c => c.Entrenador).Include(c => c.Rol).FirstOrDefaultAsync(c => c.ClienteId == id);
            if (cliente == null) return NotFound();
            return View(cliente);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var cliente = await _context.Clientes.FindAsync(id);
            if (cliente != null)
            {
                _context.Clientes.Remove(cliente);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        private bool ClienteExists(int id) => _context.Clientes.Any(e => e.ClienteId == id);
    }
}
