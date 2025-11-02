using SistemaInteligenteX.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace SistemaInteligenteX.Infrastructure.Context
{
    public class AppDbContext : DbContext
    {
        public DbSet<Cidadao> Cidadaos { get; set; } = null!;

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Cidadao>(entity =>
            {
                entity.OwnsOne(c => c.Endereco, endereco =>
                {
                    endereco.ToTable("Enderecos");
                    endereco.WithOwner().HasForeignKey("CidadaoId");
                    endereco.Property(e => e.Logradouro).HasColumnName("Logradouro");
                    endereco.Property(e => e.Numero).HasColumnName("Numero");
                    endereco.Property(e => e.Bairro).HasColumnName("Bairro");
                    endereco.Property(e => e.Cidade).HasColumnName("Cidade");
                    endereco.Property(e => e.Estado).HasColumnName("Estado");
                    endereco.Property(e => e.Cep).HasColumnName("Cep");
                });
            });
        }
    }
}
