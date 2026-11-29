using TechRepairCR.Exceptions;
using TechRepairCR.Models;
using TechRepairCR.Repositories;

namespace TechRepairCR.Services
{
    public class ClienteService(IClienteRepository clienteRepository) : IClienteService
    {
        public Task<List<Cliente>> ObtenerTodosAsync()
        {
            return clienteRepository.GetAllAsync();
        }

        public async Task<Cliente> ObtenerPorIdAsync(int id)
        {
            return await clienteRepository.GetByIdAsync(id)
                ?? throw new RecursoNoEncontradoException("Cliente", id);
        }

        public async Task<Cliente> CrearAsync(Cliente cliente)
        {
            ArgumentNullException.ThrowIfNull(cliente);

            cliente.Id = 0;
            await clienteRepository.AddAsync(cliente);
            return cliente;
        }

        public async Task<Cliente> ActualizarAsync(int id, Cliente cliente)
        {
            ArgumentNullException.ThrowIfNull(cliente);

            var existente = await ObtenerPorIdAsync(id);

            existente.Nombre = cliente.Nombre;
            existente.Telefono = cliente.Telefono;
            existente.Correo = cliente.Correo;

            await clienteRepository.UpdateAsync(existente);
            return existente;
        }

        public async Task EliminarAsync(int id)
        {
            var cliente = await ObtenerPorIdAsync(id);

            if (await clienteRepository.TieneOrdenesAsync(id))
            {
                throw new ConflictoNegocioException(
                    "No se puede eliminar el cliente porque tiene órdenes de servicio asociadas.");
            }

            await clienteRepository.DeleteAsync(cliente);
        }
    }
}
