using Microsoft.EntityFrameworkCore;
using WheelsSystem.Models;

namespace WheelsSystem.Data
{
    public class BicicletaDbContext : DbContext
    {
        public BicicletaDbContext(DbContextOptions<BicicletaDbContext> options) : base(options)
        {
        }

        public DbSet<Bicicleta> Bicicletas { get; set; }
        public DbSet<Aluguel> Alugueis { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Bicicleta>()
                .Property(b => b.PrecoDiaria)
                .HasPrecision(10, 2);
        }
    }
}
