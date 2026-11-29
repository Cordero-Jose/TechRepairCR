using TechRepairCR.Models;

namespace TechRepairCR.Services
{
    public interface IClienteService
    {
        Task<List<Cliente>> ObtenerTodosAsync();
        Task<Cliente> ObtenerPorIdAsync(int id);
        Task<Cliente> CrearAsync(Cliente cliente);
        Task<Cliente> ActualizarAsync(int id, Cliente cliente);
        Task EliminarAsync(int id);
    }
}
