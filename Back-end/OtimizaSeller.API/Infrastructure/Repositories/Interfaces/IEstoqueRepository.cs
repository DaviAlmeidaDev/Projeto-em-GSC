using OtimizaSeller.API.Application.DTOs.Requests;
using OtimizaSeller.API.Application.DTOs.Res;
using OtimizaSeller.API.Application.DTOs.Responses;
using OtimizaSeller.API.Domain.Entities;

namespace OtimizaSeller.API.Infrastructure.Repositories.Interfaces
{
    public interface IEstoqueRepository
    {
        public Task AddBatchAsync(Estoque estoque);
        public Task AddAsync(EstoqueProdutos estoqueProduto);
        public Task<Estoque?> GetBatchByIdAsync(int idCliente);
        public Task<List<EstoqueProdutos?>> GetByIdAsync(int idEstoque);
        public Task UpdateAsync(EstoqueProdutos estoqueProduto);
        public Task DeleteAsync(int idEstoque, int idClientes);
    }
}
