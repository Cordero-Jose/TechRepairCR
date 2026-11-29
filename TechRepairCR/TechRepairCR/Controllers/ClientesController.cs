using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechRepairCR.Exceptions;
using TechRepairCR.Models;
using TechRepairCR.Services;

namespace TechRepairCR.Controllers
{
    [Authorize]
    public class ClientesController(IClienteService clienteService) : Controller
    {
        // GET: Clientes
        public async Task<IActionResult> Index()
        {
            var clientes = await clienteService.ObtenerTodosAsync();
            return View(clientes);
        }

        // GET: Clientes/Details/5
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var cliente = await clienteService.ObtenerPorIdAsync(id);
                return View(cliente);
            }
            catch (RecursoNoEncontradoException)
            {
                return NotFound();
            }
        }

        // GET: Clientes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Clientes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nombre,Telefono,Correo")] Cliente cliente)
        {
            if (!ModelState.IsValid)
            {
                return View(cliente);
            }

            try
            {
                await clienteService.CrearAsync(cliente);
                TempData["SuccessMessage"] = "El cliente se creó correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (ValidacionNegocioException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(cliente);
            }
        }

        // GET: Clientes/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var cliente = await clienteService.ObtenerPorIdAsync(id);
                return View(cliente);
            }
            catch (RecursoNoEncontradoException)
            {
                return NotFound();
            }
        }

        // POST: Clientes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Telefono,Correo")] Cliente cliente)
        {
            if (id != cliente.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(cliente);
            }

            try
            {
                await clienteService.ActualizarAsync(id, cliente);
                TempData["SuccessMessage"] = "El cliente se actualizó correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (RecursoNoEncontradoException)
            {
                return NotFound();
            }
            catch (ValidacionNegocioException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(cliente);
            }
        }

        // GET: Clientes/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var cliente = await clienteService.ObtenerPorIdAsync(id);
                return View(cliente);
            }
            catch (RecursoNoEncontradoException)
            {
                return NotFound();
            }
        }

        // POST: Clientes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                await clienteService.EliminarAsync(id);
                TempData["SuccessMessage"] = "El cliente se eliminó correctamente.";
            }
            catch (RecursoNoEncontradoException)
            {
                TempData["ErrorMessage"] = "El cliente que intenta eliminar ya no existe.";
            }
            catch (ConflictoNegocioException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
