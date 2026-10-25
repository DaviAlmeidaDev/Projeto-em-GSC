using OtimizaSeller.API.Application.DTOs.Requests;
using OtimizaSeller.API.Application.DTOs.Res;
using OtimizaSeller.API.Application.DTOs.Responses;
using OtimizaSeller.API.Domain.Entities;

namespace OtimizaSeller.API.Infrastructure.Repositories.Interfaces
{
    public interface IEstoqueRepository
    {
        public Task AddBatchAsync(Estoque estoque);
        public Task AddEstoqueAsync(EstoqueProdutos estoqueProduto);
        public Task AddProdutoAsync(Produto produto);
        public Task<Estoque?> GetByClienteIdAsync(int idCliente);
        public Task<List<EstoqueProdutos>> GetByEstoqueIdAsync(int idEstoque);
        public Task<EstoqueProdutos?> GetByProdutoIdAsync(int idEstoque, int idProduto);
        public Task UpdateAsync(EstoqueProdutos estoqueProduto);
        public Task DeleteAsync(int idEstoque, int idClientes);
    }
}
