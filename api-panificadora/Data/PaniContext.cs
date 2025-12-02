using api_panificadora.Entities;
using Microsoft.EntityFrameworkCore;

namespace api_panificadora.Data
{
    public class PaniContext : DbContext
    {
        public PaniContext(DbContextOptions<PaniContext> options) : base(options) { }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Produto> Produtos { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Pedido>()
                .OwnsMany(p => p.Itens);
        }
    }
}
