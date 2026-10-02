using OtimizaSeller.API.Domain.Entities;
using OtimizaSeller.API.Infrastructure.Context;

namespace OtimizaSeller.API.Infrastructure.Repositories
{
    public class HistoricoVendaRepository
    {
        public readonly OtimizaSellerDbContext _repository;

        public HistoricoVendaRepository(OtimizaSellerDbContext repository) 
        {
            _repository = repository;
        }

        public async Task AddAsync(HistoricoVenda historicoVenda)
        {
            await _repository.HistoricosVendas.AddAsync(historicoVenda);
        }
    }
}
