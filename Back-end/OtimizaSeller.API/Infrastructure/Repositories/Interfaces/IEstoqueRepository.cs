using OtimizaSeller.API.Application.DTOs.Requests;
using OtimizaSeller.API.Application.DTOs.Res;
using OtimizaSeller.API.Application.DTOs.Responses;
using OtimizaSeller.API.Domain.Entities;

namespace OtimizaSeller.API.Infrastructure.Repositories.Interfaces
{
    public interface IEstoqueRepository
    {
        public Task<Estoque?> GetByIdAsync(int id);
        public Task<List<Estoque>> GetAllAsync();
        public Task<Estoque> AddAsync(Estoque estoque);
        public Task UpdateAsync(Estoque estoque);
        public Task DeleteAsync(Estoque estoque);

    }
}
