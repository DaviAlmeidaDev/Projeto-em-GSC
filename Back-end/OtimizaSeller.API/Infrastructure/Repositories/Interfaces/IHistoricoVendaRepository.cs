using OtimizaSeller.API.Domain.Entities;

namespace OtimizaSeller.API.Infrastructure.Repositories.Interfaces
{
    public interface IHistoricoVendaRepository
    {
        public Task AddAsync(HistoricoVenda historicoVenda);
        public Task<HistoricoVenda?> GetByIdAsync(int idVenda);
        public Task<List<HistoricoVenda>> GetAllAsync(int idCliente);
        public Task DeleteAsync(int idCliente);
    }
}
