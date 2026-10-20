using OtimizaSeller.API.Application.DTOs.Requests;
using OtimizaSeller.API.Application.DTOs.Res;
using OtimizaSeller.API.Domain.Entities;

namespace OtimizaSeller.API.Infrastructure.Repositories.Interfaces
{
    public interface IEstoqueProdutosRepository
    {
        public Task<EstoqueProdutos?> GetByIdAsync(int idEstoqueProdutos);
        public Task<List<EstoqueProdutos?>> GetByIdsAsync(int idEstoque, int idClientes);
        public Task<List<EstoqueProdutos>> GetAllAsync();
        public Task AddAsync(EstoqueProdutos estoqueProduto);
        public Task AddBatchAsync(Estoque estoque);
        public Task UpdateAsync(EstoqueProdutos estoqueProduto);
        public Task DeleteAsync(int idEstoque, int idClientes);
    }
}
