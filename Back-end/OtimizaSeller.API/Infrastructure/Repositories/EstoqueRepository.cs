using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.EntityFrameworkCore;
using OtimizaSeller.API.Application.DTOs.Responses;
using OtimizaSeller.API.Domain.Entities;
using OtimizaSeller.API.Infrastructure.Context;
using OtimizaSeller.API.Infrastructure.Repositories.Interfaces;

namespace OtimizaSeller.API.Infrastructure.Repositories
{
    public class EstoqueRepository : IEstoqueRepository
    {
        private readonly OtimizaSellerDbContext _dbContext;

        public EstoqueRepository(OtimizaSellerDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Estoque?> GetByIdAsync(int id)
        {
            return await _dbContext.Estoques
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.IdEstoque == id);
        }

        public async Task<List<Estoque>> GetAllAsync()
        {
            return await _dbContext.Estoques
                .AsNoTracking()
                .ToListAsync();
        }
        public async Task<Estoque> AddAsync(Estoque estoque)
        {
            await _dbContext.Estoques.AddAsync(estoque);
            await _dbContext.SaveChangesAsync();

            return estoque;
        }

        public async Task UpdateAsync(Estoque estoque)
        {
            _dbContext.Estoques.Update(estoque);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(Estoque estoque)
        {
            _dbContext.Estoques.Remove(estoque);
            await _dbContext.SaveChangesAsync();
        }

    }
}
