using TechRepairCR.Models;

namespace TechRepairCR.Services
{
    public interface IOrdenService
    {
        Task<List<OrdenServicio>> ObtenerTodasAsync();
        Task<OrdenServicio> ObtenerPorIdAsync(int id);
        Task<OrdenServicio> CrearAsync(OrdenServicio orden);
        Task<OrdenServicio> ActualizarAsync(int id, OrdenServicio orden);
        Task EliminarAsync(int id);
        Task<OrdenServicio> AvanzarEstadoAsync(int id);
    }
}
