using TechRepairCR.Models;

namespace TechRepairCR.Repositories
{
    public interface ITipoServicioRepository
    {
        Task<TipoServicio?> GetByIdAsync(int id);
    }
}
