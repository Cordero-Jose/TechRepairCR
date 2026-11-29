using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechRepairCR.Dtos;
using TechRepairCR.Filters;
using TechRepairCR.Models;
using TechRepairCR.Services;

namespace TechRepairCR.Controllers.Api
{
    [ApiController]
    [Authorize]
    [Route("api/ordenes")]
    [TypeFilter(typeof(ApiExceptionFilter))]
    public class OrdenesApiController(IOrdenService ordenService) : ControllerBase
    {
        // GET /api/ordenes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<OrdenDto>>> GetAll()
        {
            var ordenes = await ordenService.ObtenerTodasAsync();
            return Ok(ordenes.Select(OrdenDto.FromEntity));
        }

        // GET /api/ordenes/{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<OrdenDto>> GetById(int id)
        {
            var orden = await ordenService.ObtenerPorIdAsync(id);
            return Ok(OrdenDto.FromEntity(orden));
        }

        // POST /api/ordenes
        [HttpPost]
        public async Task<ActionResult<OrdenDto>> Create(OrdenRequestDto request)
        {
            var creada = await ordenService.CrearAsync(ToEntity(request));
            var orden = await ordenService.ObtenerPorIdAsync(creada.Id);
            return CreatedAtAction(nameof(GetById), new { id = orden.Id }, OrdenDto.FromEntity(orden));
        }

        // PUT /api/ordenes/{id}
        [HttpPut("{id:int}")]
        public async Task<ActionResult<OrdenDto>> Update(int id, OrdenRequestDto request)
        {
            await ordenService.ActualizarAsync(id, ToEntity(request));
            var orden = await ordenService.ObtenerPorIdAsync(id);
            return Ok(OrdenDto.FromEntity(orden));
        }

        // DELETE /api/ordenes/{id}
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await ordenService.EliminarAsync(id);
            return Ok(new { mensaje = "La orden se eliminó correctamente." });
        }

        // PUT /api/ordenes/{id}/estado
        [HttpPut("{id:int}/estado")]
        public async Task<ActionResult<OrdenDto>> AvanzarEstado(int id)
        {
            await ordenService.AvanzarEstadoAsync(id);
            var orden = await ordenService.ObtenerPorIdAsync(id);
            return Ok(OrdenDto.FromEntity(orden));
        }

        private static OrdenServicio ToEntity(OrdenRequestDto request) => new()
        {
            ClienteId = request.ClienteId,
            TipoServicioId = request.TipoServicioId,
            Equipo = request.Equipo,
            DescripcionProblema = request.DescripcionProblema,
            CostoEstimado = request.CostoEstimado
        };
    }
}
