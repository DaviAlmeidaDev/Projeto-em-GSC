using Microsoft.EntityFrameworkCore;
using OtimizaSeller.API.Domain.Entities;

namespace OtimizaSeller.API.Infrastructure.Context
{
    public class OtimizaSellerDbContext : DbContext
    {
        public OtimizaSellerDbContext(DbContextOptions<OtimizaSellerDbContext> options) : base(options)
        { 
        }

        public DbSet<Estoque> Estoques { get; set; }
        public DbSet<Produto> Produtos { get; set; }
        public DbSet<EstoqueProdutos> EstoquesProdutos { get; set; }
        public DbSet<HistoricoVendasLote> HistoricosVendasLotes { get; set; }
        public DbSet<HistoricoVendas> HistoricosVendas { get; set; }

    }
}
