using Microsoft.EntityFrameworkCore;
using OtimizaSeller.API.Domain.Entities;

namespace OtimizaSeller.API.Infrastructure.Context
{
    public class OtimizaSellerDbContext : DbContext
    {
        public OtimizaSellerDbContext(DbContextOptions<OtimizaSellerDbContext> options) : base(options)
        {
        }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Estoque> Estoques { get; set; }
        public DbSet<Produto> Produtos { get; set; }
        public DbSet<HistoricoVendasLote> HistoricosVendasLotes { get; set; }
        public DbSet<HistoricoVendas> HistoricosVendas { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Venda> Vendas { get; set; }

    }
}
