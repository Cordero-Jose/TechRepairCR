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

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<OrdenServicio>()
                .HasOne(o => o.Cliente)
                .WithMany(c => c.OrdenesServicio)
                .HasForeignKey(o => o.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
