using Microsoft.EntityFrameworkCore;
using OtimizaSeller.API.Domain.Entities;
using OtimizaSeller.API.Infrastructure.Context;
using OtimizaSeller.API.Infrastructure.Repositories.Interfaces;

namespace OtimizaSeller.API.Infrastructure.Repositories
{
    public class HistoricoVendaRepository : IHistoricoVendaRepository
    {
        public readonly OtimizaSellerDbContext _repository;

        public HistoricoVendaRepository(OtimizaSellerDbContext repository) 
        {
            _repository = repository;
        }

        public async Task AddAsync(List<HistoricoVenda> historicoVendas)
        {
            await _repository.HistoricosVendas.AddRangeAsync(historicoVendas);
        }

        public async Task<HistoricoVenda?> GetByIdAsync(int idVenda) 
        {
            HistoricoVenda? resultado = await (from historicoVenda in _repository.HistoricosVendas
                                               .Include(v => v.Produto).AsNoTracking()
                                               where historicoVenda.IdVenda == idVenda
                                               select historicoVenda).
                                               FirstOrDefaultAsync();

            return resultado;
        }

        public async Task<List<HistoricoVenda>> GetAllAsync(int idCliente) 
        {
            List<HistoricoVenda> resultados = await (from historicoVenda in _repository.HistoricosVendas
                                                     .Include(v => v.Produto).AsNoTracking()
                                                     where historicoVenda.IdCliente == idCliente
                                                     select historicoVenda).ToListAsync();

            return resultados;
        }

        public async Task DeleteAsync(int idCliente) 
        {
            await _repository.HistoricosVendas.Where(historicoVenda => historicoVenda.IdCliente == idCliente)
                .ExecuteDeleteAsync();
        }
    }
}
