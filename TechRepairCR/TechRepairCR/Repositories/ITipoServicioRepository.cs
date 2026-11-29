using TechRepairCR.Models;

namespace TechRepairCR.Repositories
{
    public interface ITipoServicioRepository
    {
        Task<List<TipoServicio>> GetAllAsync();
        Task<TipoServicio?> GetByIdAsync(int id);
    }
}
