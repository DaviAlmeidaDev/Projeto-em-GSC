using OtimizaSeller.API.Domain.Entities;

namespace OtimizaSeller.API.Infrastructure.Repositories.Interfaces
{
    public interface IVendaRepository
    {
        public Task AddAsync(Venda venda);
        public Task<Venda?> GetByIdAsync(int id);
        public Task<List<Venda>> GetByAllAsync();
        public Task<List<Venda>> GetByProdutoAsync(int idProduto);
        public Task UpdateAsync(Venda venda);
        public Task DeleteAsync(int id);
    }
}