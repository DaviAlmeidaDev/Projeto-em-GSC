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
            
        public async Task<OtimizaSellerRes<List<DetailsEstoqueRes>>> RegisterProdutoAsync(RegisterProdutoReq dto)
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

            Estoque? estoque = await _repository.GetBatchByIdAsync(1);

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

            EstoqueProdutos novoEstoqueProduto = new EstoqueProdutos
            {
                IdEstoque = estoque.IdEstoque,
                IdProduto = 1,
                QuantidadeAtual = dto.QuantidadeAtual,
                QuantidadeMinima = dto.QuantidadeMinima,
                QuantidadeMaxima = dto.QuantidadeMaxima,
                CustoUnitario = dto.CustoUnitario,
                DataUltimaAtualizacao = DateTime.UtcNow
            };

            await _repository.AddAsync(novoEstoqueProduto);

            List<EstoqueProdutos>? estoqueProdutos = await _repository.GetByIdAsync(novoEstoqueProduto.IdEstoque);
            List<DetailsEstoqueRes> detailsEstoqueRes = estoqueProdutos.Select(h => h!.ToResponse()).ToList();
            return OtimizaSellerRes<List<DetailsEstoqueRes>>.Sucesso(detailsEstoqueRes, "Produto registrado com sucesso.");
        }


        public async Task<OtimizaSellerRes<List<DetailsEstoqueRes>>> ListByClienteIdAsync(int idUsuario)
        {
            if (idUsuario <= 0)
                throw new RequisicaoInvalidaException("ID de usuário está inválido!");

            Estoque? estoque = await _repository.GetBatchByIdAsync(1);

            if (estoque == null)
                throw new RequisicaoInvalidaException("Não há produtos registrados em estoque!");

            List<EstoqueProdutos> estoqueProdutos = await _repository.GetByIdAsync(estoque.IdEstoque);
            List<DetailsEstoqueRes> detailsEstoqueRes = estoqueProdutos.Select(h => h.ToResponse()).ToList();
            return OtimizaSellerRes<List<DetailsEstoqueRes>>.Sucesso(detailsEstoqueRes, "Estoque retornado com sucesso.");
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

