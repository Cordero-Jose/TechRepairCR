using TechRepairCR.Data;
using TechRepairCR.Models;

namespace TechRepairCR.Repositories
{
    public class TipoServicioRepository(ApplicationDbContext context) : ITipoServicioRepository
    {
        public async Task<TipoServicio?> GetByIdAsync(int id)
        {
            return await context.TiposServicio.FindAsync(id);
        }
    }
}
