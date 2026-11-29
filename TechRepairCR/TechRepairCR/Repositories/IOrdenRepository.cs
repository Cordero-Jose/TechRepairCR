using TechRepairCR.Models;

namespace TechRepairCR.Repositories
{
    public interface IOrdenRepository
    {
        Task<List<OrdenServicio>> GetAllAsync();
        Task<OrdenServicio?> GetByIdAsync(int id);
        Task AddAsync(OrdenServicio orden);
        Task UpdateAsync(OrdenServicio orden);
        Task DeleteAsync(OrdenServicio orden);
    }
}
