using OtimizaSeller.API.Domain.Entities;

namespace OtimizaSeller.API.Infrastructure.Repositories.Interfaces
{
    public interface IHistoricoVendasRepository
    {
        public Task AddBatchAsync(HistoricoVendasLote historicoVendasLote);
        public Task AddAsync(List<HistoricoVendas> historicoVendas);
        public Task<List<HistoricoVendas?>> GetByIdsAsync(int idCliente, int idVendaLote);
        public Task<List<HistoricoVendasLote?>> GetAllBatchsByIdAsync(int idCliente, int pageNumber, int pageSize);
        public Task<List<HistoricoVendas?>> GetAllVendasByProduto(int idProduto);
        public Task<int> CountBatchsByIdAsync(int idCliente);

        //public Task<List<HistoricoVendas>> GetAllAsync(int idCliente);
        public Task DeleteAsync(int idVendaLote);
    }
}
