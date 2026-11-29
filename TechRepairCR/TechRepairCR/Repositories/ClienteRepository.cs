using Microsoft.EntityFrameworkCore;
using TechRepairCR.Data;
using TechRepairCR.Models;

namespace TechRepairCR.Repositories
{
    public class ClienteRepository(ApplicationDbContext context) : IClienteRepository
    {
        public async Task<List<Cliente>> GetAllAsync()
        {
            return await context.Clientes
                .AsNoTracking()
                .OrderBy(c => c.Nombre)
                .ToListAsync();
        }

        public async Task<Cliente?> GetByIdAsync(int id)
        {
            return await context.Clientes.FindAsync(id);
        }

        public async Task AddAsync(Cliente cliente)
        {
            await context.Clientes.AddAsync(cliente);
            await context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Cliente cliente)
        {
            context.Clientes.Update(cliente);
            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Cliente cliente)
        {
            context.Clientes.Remove(cliente);
            await context.SaveChangesAsync();
        }

        public async Task<bool> TieneOrdenesAsync(int clienteId)
        {
            return await context.OrdenesServicio.AnyAsync(o => o.ClienteId == clienteId);
        }
    }
}
