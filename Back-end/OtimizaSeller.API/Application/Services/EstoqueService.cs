using OtimizaSeller.API.Application.DTOs.Requests;
using OtimizaSeller.API.Application.DTOs.Res;
using OtimizaSeller.API.Application.DTOs.Responses;
using OtimizaSeller.API.Application.Services.Interface;
using OtimizaSeller.API.Domain.Entities;
using OtimizaSeller.API.Domain.Exceptions;
using OtimizaSeller.API.Extensions;
using OtimizaSeller.API.Infrastructure.Repositories;
using OtimizaSeller.API.Infrastructure.Repositories.Interfaces;

namespace OtimizaSeller.API.Application.Services
{
    public class EstoqueService : IEstoqueService
    {
        private readonly IEstoqueRepository _repository;

        public EstoqueService(IEstoqueRepository repository)
        {
            _repository = repository;
        }
            
        public async Task<OtimizaSellerRes<List<ListEstoqueRes>>> RegisterProdutoAsync(RegisterProdutoReq dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(Domain.Entities.EstoqueProdutos));
            
            if (dto.QuantidadeAtual < 0 || dto.QuantidadeMinima < 0 || dto.QuantidadeMaxima < 0)
                throw new RequisicaoInvalidaException("As quantidades não podem ser negativas.");

            if (dto.QuantidadeMinima > dto.QuantidadeMaxima)
                throw new RequisicaoInvalidaException("A quantidade mínima não pode ser maior que a máxima.");
            
            if (dto.QuantidadeAtual > dto.QuantidadeMaxima)
                throw new RequisicaoInvalidaException("A quantidade atual não pode ultrapassar a máxima.");

            if (dto.CustoUnitario < 0)
                       throw new RequisicaoInvalidaException("O custo unitário não pode ser negativo.");

            Estoque? estoque = await _repository.GetByClienteIdAsync(1);

            if (estoque == null)
            {
                Estoque novoEstoque = new Estoque
                {
                    IdCliente = 1,
                    DataCriacao = DateOnly.FromDateTime(DateTime.UtcNow)
                };

                await _repository.AddBatchAsync(novoEstoque);

                estoque = novoEstoque;
            }

            Produto novoProduto = new()
            {
                IdEstoque = estoque.IdEstoque,
                NomeProduto = dto.NomeProduto,
                DescricaoProduto = dto.DescricaoProduto,
                CustoUnitario = dto.CustoUnitario,
                Ativo = true,
                DataCriacao = DateOnly.FromDateTime(DateTime.UtcNow)
            };

            await _repository.AddProdutoAsync(novoProduto);

            EstoqueProdutos novoEstoqueProduto = new ()
            {
                IdEstoque = estoque.IdEstoque,
                IdProduto = novoProduto.IdProduto,
                QuantidadeAtual = dto.QuantidadeAtual,
                QuantidadeMinima = dto.QuantidadeMinima,
                QuantidadeMaxima = dto.QuantidadeMaxima,
                DataUltimaAtualizacao = DateTime.UtcNow
            };

            await _repository.AddEstoqueAsync(novoEstoqueProduto);

            List<EstoqueProdutos>? estoqueProdutos = await _repository.GetByEstoqueIdAsync(novoEstoqueProduto.IdEstoque);
            List<ListEstoqueRes> detailsEstoqueRes = estoqueProdutos.Select(h => h!.ToResponse()).ToList();
            return OtimizaSellerRes<List<ListEstoqueRes>>.Sucesso(detailsEstoqueRes, "Produto registrado com sucesso.");
        }

        public async Task<OtimizaSellerRes<DetailsProdutoRes>> GetByProdutoIdAsync(GetDetailsProdutoReq dto)
        {
            if (dto == null)
                throw new ArgumentException(nameof(dto));

            if (dto.IdEstoque <= 0)
                throw new RequisicaoInvalidaException("ID do estoque está inválido!");

            if (dto.IdProduto <= 0)
                throw new RequisicaoInvalidaException("ID do produto está inválido!");

            EstoqueProdutos? produto = await _repository.GetByProdutoIdAsync(dto.IdEstoque, dto.IdProduto);
            
            if (produto == null)
                throw new NaoEncontradoException("Não foi possível encontrar o produto pelo ID inserido!");

                return OtimizaSellerRes<DetailsProdutoRes>.Sucesso(produto.ToProdutoResponse(), "Produto retornado com sucesso.");
        }

        public async Task<OtimizaSellerRes<List<ListEstoqueRes>>> ListEstoqueAsync(int idUsuario)
        {
            if (idUsuario <= 0)
                throw new RequisicaoInvalidaException("ID de usuário está inválido!");

            Estoque? estoque = await _repository.GetByClienteIdAsync(1);

            if (estoque == null)
                throw new RequisicaoInvalidaException("Não há produtos registrados em estoque!");

            List<EstoqueProdutos> estoqueProdutos = await _repository.GetByEstoqueIdAsync(estoque.IdEstoque);
            List<ListEstoqueRes> detailsEstoqueRes = estoqueProdutos.Select(h => h.ToResponse()).ToList();
            return OtimizaSellerRes<List<ListEstoqueRes>>.Sucesso(detailsEstoqueRes, "Estoque retornado com sucesso.");
        }

        //public async Task RemoveAsync(GetDetailsEstoqueProdutosReq removeEstoqueProduto)
        //{
        //    if (removeEstoqueProduto.IdEstoqueProdutos <= 0)
        //        throw new RequisicaoInvalidaException("ID Estoque - Produto é obrigatório!");

        //    await _repository.DeleteAsync(removeEstoqueProduto.IdEstoque, removeEstoqueProduto.IdCliente);
        //}
        //public async Task<OtimizaSellerRes<EstoqueProdutos>> GetDetailsByIdAsync(DetailsEstoqueProdutosRes EstoqueProduto)
        //{
        //    if (EstoqueProduto.IdEstoqueProdutos <= 0)
        //        throw new ArgumentNullException(nameof(Domain.Entities.EstoqueProdutos));

        //    var estoqueProduto = await _repository.GetByIdAsync(EstoqueProduto.IdProduto);

        //    if (estoqueProduto == null)
        //    {
        //        throw new RequisicaoInvalidaException(
        //            "Relacionamento entre estoque e produto não encontrado.");
        //    }

        //    return OtimizaSellerRes<EstoqueProdutos>.Sucesso(estoqueProduto, "Processamento Concluído com sucesso!");

        //public async Task<OtimizaSellerRes<EstoqueProdutos>> UpdateAsync(EstoqueProdutos estoqueProduto)
        //{
        //    if (estoqueProduto.IdEstoqueProdutos <= 0)
        //        throw new RequisicaoInvalidaException("ID Estoque - Produto inválido!");

        //    var estoque = await _repository.GetByIdAsync(estoqueProduto.IdEstoqueProdutos);

        //    if (estoque == null)
        //    {
        //        throw new RequisicaoInvalidaException("Estoque inexistente!");
        //    }

        //    estoque.IdProduto = estoqueProduto.IdProduto;
        //    estoque.IdEstoque = estoqueProduto.IdEstoque;
        //    estoque.QuantidadeAtual = estoqueProduto.QuantidadeAtual;
        //    estoque.QuantidadeMinima = estoqueProduto.QuantidadeMinima;
        //    estoque.QuantidadeMaxima = estoqueProduto.QuantidadeMaxima;
        //    estoque.CustoUnitario = estoqueProduto.CustoUnitario;
        //    estoque.DataUltimaAtualizacao = DateTime.Now;

        //    await _repository.UpdateAsync(estoque);

        //    return OtimizaSellerRes<EstoqueProdutos>.Sucesso(estoque, "Estoque atualizado com sucesso.");
        //}
    }
}

