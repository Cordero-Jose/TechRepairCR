using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TechRepairCR.Models;

namespace TechRepairCR.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext(options)
    {
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<TipoServicio> TiposServicio { get; set; }
        public DbSet<OrdenServicio> OrdenesServicio { get; set; }
    }
}
