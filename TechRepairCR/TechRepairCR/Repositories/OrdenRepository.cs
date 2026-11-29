using Microsoft.EntityFrameworkCore;
using TechRepairCR.Data;
using TechRepairCR.Models;

namespace TechRepairCR.Repositories
{
    public class OrdenRepository(ApplicationDbContext context) : IOrdenRepository
    {
        public async Task<List<OrdenServicio>> GetAllAsync()
        {
            return await context.OrdenesServicio
                .AsNoTracking()
                .Include(o => o.Cliente)
                .Include(o => o.TipoServicio)
                .OrderByDescending(o => o.FechaIngreso)
                .ToListAsync();
        }

        public async Task<OrdenServicio?> GetByIdAsync(int id)
        {
            return await context.OrdenesServicio
                .Include(o => o.Cliente)
                .Include(o => o.TipoServicio)
                .FirstOrDefaultAsync(o => o.Id == id);
        }

        public async Task AddAsync(OrdenServicio orden)
        {
            await context.OrdenesServicio.AddAsync(orden);
            await context.SaveChangesAsync();
        }

        public async Task UpdateAsync(OrdenServicio orden)
        {
            context.OrdenesServicio.Update(orden);
            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(OrdenServicio orden)
        {
            context.OrdenesServicio.Remove(orden);
            await context.SaveChangesAsync();
        }
    }
}
