using OtimizaSeller.API.Application.DTOs.Requests;
using OtimizaSeller.API.Application.DTOs.Res;
using OtimizaSeller.API.Application.DTOs.Responses;
using OtimizaSeller.API.Domain.Entities;

namespace OtimizaSeller.API.Infrastructure.Repositories.Interfaces
{
    public interface IEstoqueRepository
    {
        public Task AddAsync(Estoque estoque);
        public Task AddProtudoAsync(Produto produto);
        public Task<Estoque?> GetByIdClienteAsync(int idCliente);
        public Task<Produto?> GetByNomeAsync(string nomeProduto, int idEstoque);
        public Task<Produto?> GetProdutoByIdAsync(int idProduto);
        public Task<List<Produto>> GetProdutosByIdAsync(int idEstoque, int pageNumber, int pageSize);
        public Task<List<Produto>?> GetAllProdutosByEstoque(int idEstoque);
        public Task<int> CountProdutosByIdAync(int idEstoque);
        public Task<bool> CheckProdutosVendaByIdAync(int idProduto);

        public Task UpdateProdutoAsync(Produto produto);
        public Task DeleteAsync(int idEstoque);
        public Task DeleteProdutoAsync(int idProduto);
    }
}
