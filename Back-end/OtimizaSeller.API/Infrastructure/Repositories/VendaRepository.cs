using Microsoft.EntityFrameworkCore;
using OtimizaSeller.API.Domain.Entities;
using OtimizaSeller.API.Infrastructure.Context;
using OtimizaSeller.API.Infrastructure.Repositories.Interfaces;

namespace OtimizaSeller.API.Infrastructure.Repositories
{
    public class VendaRepository : IVendaRepository
    {
        private readonly OtimizaSellerDbContext _context;
        public VendaRepository(OtimizaSellerDbContext context)
        {
            _context = context;
        }
        public async Task<Venda?> GetByIdAsync(int id)
        {
            return await _context.Vendas.FindAsync(id);
        }
        public async Task<List<Venda>> GetByProdutoAsync(int idProduto)
        {

            return await _context.Vendas
                .AsNoTracking()
                .Where(v => v.IdProduto == idProduto)
                .ToListAsync();
        }
        public async Task<List<Venda>> GetByAllAsync()
        {
            return await _context.Vendas.Include(v => v.Produto)
                                   .Include(v => v.Estoque)
                                   .AsNoTracking()
                                   .ToListAsync();
        }
        public async Task AddAsync(Venda venda)
        {
            await _context.Vendas.AddAsync(venda);
            await _context.SaveChangesAsync();
        }
        public async Task UpdateAsync(Venda venda)
        {
            await _context.Vendas.Where(v => v.IdVenda == venda.IdVenda)
                  .ExecuteUpdateAsync(setters => setters
                  .SetProperty(ve => ve.IdProduto, venda.IdProduto)
                  .SetProperty(ve => ve.IdEstoque, venda.IdEstoque)
                  .SetProperty(ve => ve.QuantidadeVendida, venda.QuantidadeVendida)
                  .SetProperty(ve => ve.DataVenda, venda.DataVenda)
                  .SetProperty(ve => ve.CustoUnitario, venda.CustoUnitario));
        }
        public async Task DeleteAsync(int id)
        {
            await _context.Vendas.Where(ve => ve.IdVenda == id)
                .ExecuteDeleteAsync();
        }
    }
}
