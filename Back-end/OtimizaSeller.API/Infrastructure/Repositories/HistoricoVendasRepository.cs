using Microsoft.EntityFrameworkCore;
using OtimizaSeller.API.Domain.Entities;
using OtimizaSeller.API.Infrastructure.Context;
using OtimizaSeller.API.Infrastructure.Repositories.Interfaces;

namespace OtimizaSeller.API.Infrastructure.Repositories
{
    public class HistoricoVendasRepository : IHistoricoVendasRepository
    {
        public readonly OtimizaSellerDbContext _dbContext;

        public HistoricoVendasRepository(OtimizaSellerDbContext repository) => _dbContext = repository;

        public async Task AddAsync(List<HistoricoVendas> historicoVendas)
        {
            await _dbContext.HistoricosVendas.AddRangeAsync(historicoVendas);
        }

        public async Task<List<HistoricoVendas?>> GetByIdAsync(int idCliente) 
        {
            List<HistoricoVendas?> resultado = await (from historicosVenda in _dbContext.HistoricosVendas
                                                      .Include(produtos => produtos.Produto.NomeProduto)
                                                      .AsNoTracking()
                                                      where historicosVenda.IdCliente == idCliente
                                                      select historicosVenda).ToListAsync();
            
            return resultado;
        }

        //public async Task<List<HistoricoVendas>> GetAllAsync(int idCliente) 
        //{
        //    List<HistoricoVendas> resultados = await (from historicoVenda in _dbContext.HistoricosVendas
        //                                             .Include(v => v.Produto).AsNoTracking()
        //                                             where historicoVenda.IdCliente == idCliente
        //                                             select historicoVenda).ToListAsync();

        //    return resultados;
        //}

        public async Task DeleteAsync(int idCliente) 
        {
            await _dbContext.HistoricosVendas.Where(historicoVenda => historicoVenda.IdCliente == idCliente)
                .ExecuteDeleteAsync();
        }
    }
}
