using CidadaniaInteligenteX.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CidadaniaInteligenteX.Infrastructure.Context
{
    public class AppDbContext : DbContext
    {
        public DbSet<Cidadao> Cidadaos { get; set; } = null!;
        public DbSet<Endereco> Enderecos { get; set; } = null!;

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Cidadao>().OwnsOne(c => c.Endereco);
        }
    }
}
