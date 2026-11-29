using TechRepairCR.Exceptions;
using TechRepairCR.Models;
using TechRepairCR.Repositories;

namespace TechRepairCR.Services
{
    public class OrdenService(
        IOrdenRepository ordenRepository,
        IClienteRepository clienteRepository,
        ITipoServicioRepository tipoServicioRepository) : IOrdenService
    {
        public Task<List<OrdenServicio>> ObtenerTodasAsync()
        {
            return ordenRepository.GetAllAsync();
        }

        public async Task<OrdenServicio> ObtenerPorIdAsync(int id)
        {
            return await ordenRepository.GetByIdAsync(id)
                ?? throw new RecursoNoEncontradoException("Orden de servicio", id);
        }

        public async Task<OrdenServicio> CrearAsync(OrdenServicio orden)
        {
            ArgumentNullException.ThrowIfNull(orden);

            ValidarDatos(orden);
            await ValidarClienteExisteAsync(orden.ClienteId);
            await ValidarTipoServicioExisteAsync(orden.TipoServicioId);

            orden.Id = 0;
            orden.FechaIngreso = DateTime.Now;
            orden.Estado = EstadoOrden.Pendiente;
            orden.FechaEntrega = null;

            await ordenRepository.AddAsync(orden);
            return orden;
        }

        public async Task<OrdenServicio> ActualizarAsync(int id, OrdenServicio orden)
        {
            ArgumentNullException.ThrowIfNull(orden);

            var existente = await ObtenerPorIdAsync(id);

            ValidarDatos(orden);
            if (existente.ClienteId != orden.ClienteId)
            {
                await ValidarClienteExisteAsync(orden.ClienteId);
            }
            await ValidarTipoServicioExisteAsync(orden.TipoServicioId);

            // Estado, FechaIngreso y FechaEntrega no se modifican aquí; el estado solo cambia con AvanzarEstadoAsync.
            existente.ClienteId = orden.ClienteId;
            existente.TipoServicioId = orden.TipoServicioId;
            existente.Equipo = orden.Equipo;
            existente.DescripcionProblema = orden.DescripcionProblema;
            existente.CostoEstimado = orden.CostoEstimado;

            await ordenRepository.UpdateAsync(existente);
            return existente;
        }

        public async Task EliminarAsync(int id)
        {
            var orden = await ObtenerPorIdAsync(id);

            if (orden.Estado != EstadoOrden.Pendiente)
            {
                throw new ConflictoNegocioException(
                    "Solo se pueden eliminar órdenes en estado Pendiente.");
            }

            await ordenRepository.DeleteAsync(orden);
        }

        public async Task<OrdenServicio> AvanzarEstadoAsync(int id)
        {
            var orden = await ObtenerPorIdAsync(id);

            switch (orden.Estado)
            {
                case EstadoOrden.Pendiente:
                    orden.Estado = EstadoOrden.EnReparacion;
                    break;
                case EstadoOrden.EnReparacion:
                    orden.Estado = EstadoOrden.Reparado;
                    break;
                case EstadoOrden.Reparado:
                    orden.Estado = EstadoOrden.Entregado;
                    orden.FechaEntrega = DateTime.Now;
                    break;
                default:
                    throw new ConflictoNegocioException(
                        "La orden ya fue entregada y no puede avanzar de estado.");
            }

            await ordenRepository.UpdateAsync(orden);
            return orden;
        }

        private static void ValidarDatos(OrdenServicio orden)
        {
            if (string.IsNullOrWhiteSpace(orden.DescripcionProblema))
            {
                throw new ValidacionNegocioException("La descripción del problema es obligatoria.");
            }

            if (orden.CostoEstimado <= 0)
            {
                throw new ValidacionNegocioException("El costo estimado debe ser mayor a cero.");
            }
        }

        private async Task ValidarClienteExisteAsync(int clienteId)
        {
            if (await clienteRepository.GetByIdAsync(clienteId) is null)
            {
                throw new RecursoNoEncontradoException("Cliente", clienteId);
            }
        }

        private async Task ValidarTipoServicioExisteAsync(int tipoServicioId)
        {
            if (await tipoServicioRepository.GetByIdAsync(tipoServicioId) is null)
            {
                throw new RecursoNoEncontradoException("Tipo de servicio", tipoServicioId);
            }
        }
    }
}
