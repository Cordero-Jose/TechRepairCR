using Microsoft.EntityFrameworkCore;
using TechRepairCR.Data;
using TechRepairCR.Models;

namespace TechRepairCR.Repositories
{
    public class TipoServicioRepository(ApplicationDbContext context) : ITipoServicioRepository
    {
        public async Task<List<TipoServicio>> GetAllAsync()
        {
            return await context.TiposServicio
                .AsNoTracking()
                .OrderBy(t => t.Nombre)
                .ToListAsync();
        }

        public async Task<TipoServicio?> GetByIdAsync(int id)
        {
            return await context.TiposServicio.FindAsync(id);
        }
    }
}
