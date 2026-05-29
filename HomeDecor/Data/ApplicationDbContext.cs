using HomeDecor.Models;
using Microsoft.EntityFrameworkCore;

namespace HomeDecor.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Categoria> CATEGORIA { get; set; }
        public DbSet<Stock> STOCK { get; set; }
        public DbSet<Movimientos> MOVIMIENTOS { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Categoria>().ToTable("CATEGORIA");
            modelBuilder.Entity<Stock>().ToTable("STOCK");
            modelBuilder.Entity<Movimientos>().ToTable("MOVIMIENTOS");

            base.OnModelCreating(modelBuilder);
        }
    }
}