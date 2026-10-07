using OtimizaSeller.API.Domain.Entities;
using OtimizaSeller.API.Application.DTOs.Requests;

namespace OtimizaSeller.API.Infrastructure.Repositories.Interfaces
{
    public interface IEstoqueRepository
    {
        public Task AddAsync(Estoque estoque);
        public Task<Estoque?> GetByIdAsync(Guid idEstoque);
        public Task<List<Estoque>> GetAllAsync(int IdProduto);
        public Task UpdateAsync(EstoqueAtualizarRequest Estoque);
        public Task<int> DeleteAsync(Guid idEstoque);

    }
}
