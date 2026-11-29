using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using TechRepairCR.Exceptions;
using TechRepairCR.Models;
using TechRepairCR.Models.ViewModels;
using TechRepairCR.Repositories;
using TechRepairCR.Services;

namespace TechRepairCR.Controllers
{
    [Authorize]
    public class OrdenesController(
        IOrdenService ordenService,
        IClienteService clienteService,
        ITipoServicioRepository tipoServicioRepository) : Controller
    {
        // GET: Ordenes
        public IActionResult Index()
        {
            return View();
        }

        // GET: Ordenes/Create
        public async Task<IActionResult> Create()
        {
            var model = new OrdenCreateViewModel();
            await CargarListasAsync(model);
            return View(model);
        }

        // POST: Ordenes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(OrdenCreateViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await CargarListasAsync(model);
                return View(model);
            }

            var orden = new OrdenServicio
            {
                ClienteId = model.ClienteId!.Value,
                TipoServicioId = model.TipoServicioId!.Value,
                Equipo = model.Equipo,
                DescripcionProblema = model.DescripcionProblema,
                CostoEstimado = model.CostoEstimado!.Value
            };

            try
            {
                await ordenService.CrearAsync(orden);
                TempData["SuccessMessage"] = "La orden de servicio se registró correctamente.";
                return RedirectToAction(nameof(Create));
            }
            catch (Exception ex) when (ex is ValidacionNegocioException or RecursoNoEncontradoException)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                await CargarListasAsync(model);
                return View(model);
            }
        }

        private async Task CargarListasAsync(OrdenCreateViewModel model)
        {
            var clientes = await clienteService.ObtenerTodosAsync();
            var tipos = await tipoServicioRepository.GetAllAsync();

            model.Clientes = new SelectList(clientes, nameof(Cliente.Id), nameof(Cliente.Nombre), model.ClienteId);
            model.TiposServicio = new SelectList(tipos, nameof(TipoServicio.Id), nameof(TipoServicio.Nombre), model.TipoServicioId);
        }
    }
}
