using DocumentFormat.OpenXml.InkML;
using Microsoft.EntityFrameworkCore;
using OtimizaSeller.API.Domain.Entities;
using OtimizaSeller.API.Infrastructure.Context;
using OtimizaSeller.API.Infrastructure.Repositories.Interfaces;

namespace OtimizaSeller.API.Infrastructure.Repositories
{
    public class EstoqueProdutosRepository //: IEstoqueProdutosRepository
    {
        private readonly OtimizaSellerDbContext _dbContext;

        //public EstoqueProdutosRepository(OtimizaSellerDbContext dbContext)
        //{
        //    _dbContext = dbContext;
        //}
        //public async Task<List<EstoqueProdutos?>> GetByIdsAsync(int idEstoque, int idClientes)
        //{
        //    return await (from estoqueProduto in _dbContext.EstoqueProdutos
        //                  .Include(e => e.Estoque).AsNoTracking()
        //                  where idEstoque == estoqueProduto.IdEstoque
        //                  && idClientes == estoqueProduto.Estoque.IdCliente
        //                  select estoqueProduto)
        //                  .ToListAsync();
        //}

        //public async Task<EstoqueProdutos?> GetByIdAsync(int idEstoqueProdutos)
        //{
        //    return await _dbContext.EstoqueProdutos
        //        .AsNoTracking()
        //        .FirstOrDefaultAsync(ep =>
        //            ep.IdEstoqueProdutos == idEstoqueProdutos);
        //}
        //public async Task<List<EstoqueProdutos>> GetAllAsync()
        //{
        //    return await _dbContext.EstoqueProdutos
        //        .AsNoTracking()
        //        .ToListAsync();
        //}
        //public async Task AddAsync(EstoqueProdutos estoqueProduto)
        //{
        //    await _dbContext.EstoqueProdutos.AddAsync(estoqueProduto);
        //    await _dbContext.SaveChangesAsync();
        //}
        //public async Task UpdateAsync(EstoqueProdutos estoqueProduto)
        //{
        //    await _dbContext.EstoqueProdutos.Where(e => e.IdEstoque == estoqueProduto.IdEstoque)
        //        .ExecuteUpdateAsync(
        //        setters => setters.SetProperty(u => u.QuantidadeAtual, estoqueProduto.QuantidadeAtual)
        //        .SetProperty(u => u.QuantidadeMinima, estoqueProduto.QuantidadeMinima)
        //        .SetProperty(u => u.QuantidadeMaxima, estoqueProduto.QuantidadeMaxima)
        //        .SetProperty(u => u.CustoUnitario, estoqueProduto.CustoUnitario)
        //        .SetProperty(u => u.DataUltimaAtualizacao, estoqueProduto.DataUltimaAtualizacao));
        //}
        //public async Task DeleteAsync(int idEstoque, int idClientes)
        //{
        //    await _dbContext.EstoqueProdutos.Where(e => e.IdEstoque == idEstoque).ExecuteDeleteAsync();
        //    await _dbContext.Estoques.Where(e => e.IdEstoque == idEstoque && e.IdCliente == idClientes).ExecuteDeleteAsync();
        //}
        //public async Task AddBatchAsync(Estoque estoque)
        //{
        //    await _dbContext.Estoques.AddAsync(estoque);
        //    await _dbContext.SaveChangesAsync();
        //}
    }
}
