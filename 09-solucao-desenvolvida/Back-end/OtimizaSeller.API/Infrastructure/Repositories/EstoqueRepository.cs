using Microsoft.EntityFrameworkCore;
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

        public async Task AddAsync(Estoque estoque) 
        {
            await _dbContext.Estoques.AddAsync(estoque);
            await _dbContext.SaveChangesAsync();
        }

        public async Task AddProtudoAsync(Produto produto) 
        {
            await _dbContext.Produtos.AddAsync(produto);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<Estoque?> GetByIdClienteAsync(int idCliente) 
        {
            return await (from estoque in _dbContext.Estoques
                          where estoque.IdCliente == idCliente
                          select estoque).FirstOrDefaultAsync();
        }

        public async Task<Produto?> GetByNomeAsync(string nomeProduto, int idEstoque) 
        {
            return await (from produto in _dbContext.Produtos
                          .AsNoTracking()
                          where produto.NomeProduto.Contains(nomeProduto)
                          && produto.IdEstoque == idEstoque
                          select produto).FirstOrDefaultAsync();
        }
       
        public async Task<Produto?> GetProdutoByIdAsync(int idProduto) 
        {
            return await (from produto in _dbContext.Produtos
                              .AsNoTracking()
                          where produto.IdProduto == idProduto
                          select produto).FirstOrDefaultAsync();
        }

        public async Task<List<Produto>> GetProdutosByIdAsync(int idEstoque, int pageNumber, int pageSize)
        {
            return await (from produto in _dbContext.Produtos
                          .Skip((pageNumber - 1) * pageSize)
                          .Take(pageSize)
                          .AsNoTracking()
                          where produto.IdEstoque == idEstoque
                          select produto).ToListAsync();
        }

        public async Task<List<Produto>?> GetAllProdutosByEstoque(int idEstoque)
        {
            return await (from produto in _dbContext.Produtos
                              .AsNoTracking()
                          where produto.IdEstoque == idEstoque
                          select produto).Distinct().ToListAsync();
        }

        public async Task<int> CountProdutosByIdAync(int idEstoque)
        {
            return await (from produto in _dbContext.Produtos
                          
                          .AsNoTracking()
                          where produto.IdEstoque == idEstoque
                          select produto).CountAsync();
        }

        public async Task<bool> CheckProdutosVendaByIdAync(int idProduto)
        {
            return await (from produto in _dbContext.HistoricosVendas
                          .AsNoTracking()
                          where produto.IdProduto == idProduto
                          select produto).AnyAsync();
        }

        public async Task UpdateProdutoAsync(Produto produto)
        {
            await _dbContext.Produtos.Where(p => p.IdProduto == produto.IdProduto)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(p => p.NomeProduto, produto.NomeProduto)
                    .SetProperty(p => p.DescricaoProduto, produto.DescricaoProduto)
                    .SetProperty(p => p.QuantidadeAtual, produto.QuantidadeAtual)
                    .SetProperty(p => p.QuantidadeMinima, produto.QuantidadeMinima)
                    .SetProperty(p => p.QuantidadeMaxima, produto.QuantidadeMaxima)
                    .SetProperty(p => p.Ativo, produto.Ativo)
                    .SetProperty(p => p.DataUltimaAlteracao, produto.DataUltimaAlteracao));
        }

        public async Task DeleteAsync(int idEstoque)
        {
            await _dbContext.Estoques.Where(e => e.IdEstoque == idEstoque)
                .ExecuteDeleteAsync();
        }

        public async Task DeleteProdutoAsync(int idProduto) 
        {
            await _dbContext.Produtos.Where(p => p.IdProduto == idProduto)
                .ExecuteDeleteAsync();
        }
    }
}
