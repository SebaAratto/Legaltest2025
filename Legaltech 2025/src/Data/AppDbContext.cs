using Legaltech2025.Models;
using Microsoft.EntityFrameworkCore;

namespace Legaltech2025.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Causa> Causas { get; set; }
        public DbSet<Documento> Documentos { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=legaltech.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Cliente>()
                .HasMany(c => c.Causas)
                .WithOne(ca => ca.Cliente)
                .HasForeignKey(ca => ca.ClienteId);

            modelBuilder.Entity<Causa>()
                .HasMany(c => c.Documentos)
                .WithOne() // Assuming one-way navigation for simplicity
                .HasForeignKey("CausaId");
        }
    }
}