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

        public async Task AddBatchAsync(Estoque estoque)
        {
            await _dbContext.Estoques.AddAsync(estoque);
            await _dbContext.SaveChangesAsync();
        }

        public async Task AddEstoqueAsync(EstoqueProdutos estoqueProduto)
        {
            await _dbContext.EstoquesProdutos.AddAsync(estoqueProduto);
            await _dbContext.SaveChangesAsync();
        }

        public async Task AddProdutoAsync(Produto produto)
        {
            await _dbContext.Produtos.AddAsync(produto);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<Estoque?> GetByClienteIdAsync(int idCliente)
        {
            Estoque? estoque = await (from Estoque in _dbContext.Estoques
                                      where Estoque.IdCliente == idCliente
                                      select Estoque).FirstOrDefaultAsync();
            return estoque;
        }

        public async Task<List<EstoqueProdutos>> GetByEstoqueIdAsync(int idEstoque)
        {
            List<EstoqueProdutos> estoqueProdutos = await (from estoqueProduto in _dbContext.EstoquesProdutos
                                                            .Include(e => e.Produto)
                                                            .AsNoTracking()
                                                            where estoqueProduto.IdEstoque == idEstoque
                                                            select estoqueProduto).ToListAsync();

            return estoqueProdutos;
        }

        public async Task<EstoqueProdutos?> GetByProdutoIdAsync(int idEstoque, int idProduto)
        {
            EstoqueProdutos? estoqueProduto = await (from produto in _dbContext.EstoquesProdutos
                                                        .Include(e => e.Produto)
                                                        .AsNoTracking()
                                                     where produto.IdEstoque == idEstoque
                                                     && produto.IdProduto == idProduto
                                                     select produto).FirstOrDefaultAsync();

            return estoqueProduto;
        }

        public async Task UpdateAsync(EstoqueProdutos estoqueProduto)
        {
            await _dbContext.EstoquesProdutos.Where(e => e.IdEstoque == estoqueProduto.IdEstoque)
                .ExecuteUpdateAsync(setters => setters
                .SetProperty(u => u.QuantidadeAtual, estoqueProduto.QuantidadeAtual)
                .SetProperty(u => u.QuantidadeMinima, estoqueProduto.QuantidadeMinima)
                .SetProperty(u => u.QuantidadeMaxima, estoqueProduto.QuantidadeMaxima)
                //.SetProperty(u => u.CustoUnitario, estoqueProduto.CustoUnitario)
                .SetProperty(u => u.DataUltimaAtualizacao, estoqueProduto.DataUltimaAtualizacao));
        }

        public async Task DeleteAsync(int idEstoque, int idClientes)
        {
            await _dbContext.EstoquesProdutos.Where(e => e.IdEstoque == idEstoque).ExecuteDeleteAsync();
            await _dbContext.Estoques.Where(e => e.IdEstoque == idEstoque && e.IdCliente == idClientes).ExecuteDeleteAsync();
        }
    }
}
