using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.EntityFrameworkCore;
using OtimizaSeller.API.Application.DTOs.Requests;
using OtimizaSeller.API.Domain.Entities;
using OtimizaSeller.API.Infrastructure.Context;
using OtimizaSeller.API.Infrastructure.Repositories.Interfaces;

namespace OtimizaSeller.API.Infrastructure.Repositories
{
    public class HistoricoVendasRepository : IHistoricoVendasRepository
    {
        public readonly OtimizaSellerDbContext _dbContext;

        public HistoricoVendasRepository(OtimizaSellerDbContext repository) => _dbContext = repository;

        public async Task AddBatchAsync(HistoricoVendasLote historicoVendasLote)
        {
            await _dbContext.HistoricosVendasLotes.AddAsync(historicoVendasLote);
            await _dbContext.SaveChangesAsync();
        }

        public async Task AddAsync(List<HistoricoVendas> historicoVendas)
        {
            await _dbContext.HistoricosVendas.AddRangeAsync(historicoVendas);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<List<HistoricoVendas?>> GetAllByIdClienteAsync(int idCliente, int pageNumber, int pageSize)
        {
            List<HistoricoVendas?> resultado = await (from historicoVendas in _dbContext.HistoricosVendas
                                                      .Skip((pageNumber - 1) * pageSize)
                                                      .Take(pageSize)
                                                      .Include(h => h.Produto)
                                                      .Include(h => h.HistoricoVendaLote)
                                                      .AsNoTracking()
                                                      where historicoVendas.HistoricoVendaLote.IdCliente == idCliente
                                                      select historicoVendas).ToListAsync();

            return resultado;
        }

        public async Task<List<HistoricoVendas?>> GetAllByIdAsync(int idVendaLote)
        {
            List<HistoricoVendas?> resultado = await (from historicoVendas in _dbContext.HistoricosVendas
                                                      .Include(h => h.Produto)
                                                      .Include(h => h.HistoricoVendaLote)

                                                      .AsNoTracking()
                                                      where historicoVendas.HistoricoVendaLote.IdVendaLote == idVendaLote
                                                      select historicoVendas).ToListAsync();

            return resultado;
        }

        public async Task<int> CountVendaByIdAync(int idCliente)
        {
            return await (from historicoVenda in _dbContext.HistoricosVendas
                                                           .Include(h => h.HistoricoVendaLote)
                                                          .AsNoTracking()
                                                          where historicoVenda.HistoricoVendaLote.IdCliente == idCliente
                                                          select historicoVenda).CountAsync();        }

        public async Task<List<HistoricoVendasLote?>> GetAllBatchsByIdAsync(int idCliente, int pageNumber, int pageSize)
        {
            List<HistoricoVendasLote?> resultado = await (from historicoVendasLote in _dbContext.HistoricosVendasLotes
                                                          .Skip((pageNumber - 1) * pageSize)
                                                          .Take(pageSize)
                                                          .AsNoTracking()
                                                          where historicoVendasLote.IdCliente == idCliente
                                                          select historicoVendasLote).ToListAsync();

            return resultado;
        }

        public async Task<List<HistoricoVendas?>> GetAllVendasByProduto(int idProduto)
        {
            return await (from historicoVendas in _dbContext.HistoricosVendas
                          where historicoVendas.IdProduto == idProduto
                          select historicoVendas).ToListAsync();


        }

        //public async Task<List<HistoricoVendas>> GetAllAsync(int idCliente) 
        //{
        //    List<HistoricoVendas> resultados = await (from historicoVenda in _dbContext.HistoricosVendas
        //                                             .Include(v => v.Produto).AsNoTracking()
        //                                             where historicoVenda.IdCliente == idCliente
        //                                             select historicoVenda).ToListAsync();

        //    return resultados;
        //}

        public async Task DeleteAsync(int idVendaLote, List<int> produtos)
        {
            await _dbContext.HistoricosVendas
                .Where(h => h.HistoricoVendaLote.IdVendaLote == idVendaLote)
                .ExecuteDeleteAsync();

            await _dbContext.HistoricosVendasLotes
                .Where(h => h.IdVendaLote == idVendaLote)
                .ExecuteDeleteAsync();

            await _dbContext.Produtos
                 .Where(p => produtos.Contains(p.IdProduto))
                 .ExecuteDeleteAsync();
        }
        
        public async Task<int> CountBatchsByIdAsync(int idCliente)
        {
            return await (from historicoVendasLote in _dbContext.HistoricosVendasLotes
                          where historicoVendasLote.IdCliente == idCliente
                          select historicoVendasLote).CountAsync();
        }
    }
}
