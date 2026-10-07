using Microsoft.EntityFrameworkCore;
using OtimizaSeller.API.Application.DTOs.Requests;
using OtimizaSeller.API.Domain.Entities;

using OtimizaSeller.API.Infrastructure.Context;
using OtimizaSeller.API.Infrastructure.Repositories.Interfaces;

namespace OtimizaSeller.API.Infrastructure.Repositories
{
    public class EstoqueRepository : IEstoqueRepository
    {
        public readonly OtimizaSellerDbContext _context;

        public EstoqueRepository(OtimizaSellerDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(Estoque estoque)
        {
            await _context.Estoques.AddAsync(estoque);
        }
        public async Task<Estoque?> GetByIdAsync(Guid idEstoque)
        {
            return await _context.Estoques.FindAsync(idEstoque);
        }
        //public  async Task <Estoque?> GetByIdAsync(int idEstoque) 
        //{
        //    Estoque? resultado = await (from Estoque in _context.Estoques
        //                                where Estoque.IdEstoque == idEstoque
        //                                select Estoque).FirstOrDefaultAsync();

        //    return resultado;
        //}
        public async Task UpdateAsync(EstoqueAtualizarRequest estoque)
        {
            await _context.Estoques.Where(a => a.IdEstoque == estoque.IdEstoque)
                .ExecuteUpdateAsync(setters => setters
                .SetProperty(p => p.IdProduto, estoque.IdProduto)
                .SetProperty(p => p.QuantidadeAtual, estoque.QuantidadeAtual)
                .SetProperty(p => p.QuantidadeMinima, estoque.QuantidadeMinima)
                .SetProperty(p => p.QuantidadeMaxima, estoque.QuantidadeMaxima)
                .SetProperty(p => p.CustoUnitario, estoque.CustoUnitario)
                .SetProperty(p => p.DataCriacao, estoque.DataCriacao)
                .SetProperty(p => p.DataUltimaAtualizacao, estoque.DataUltimaAtualizacao));
        }
        public async Task<List<Estoque>> GetAllAsync(int IdProduto)
        {
            List<Estoque> resultado = await (from Estoque in _context.Estoques
                                             where Estoque.IdProduto == IdProduto
                                             select Estoque).ToListAsync();

            return resultado;
        }

        public async Task<int> DeleteAsync(Guid idEstoque)
        {
            await _context.Estoques.Where(a => a.IdEstoque == idEstoque)
                .ExecuteDeleteAsync();
            return await _context.SaveChangesAsync();
        }

    }

}
