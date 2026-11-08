using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Wordprocessing;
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
            
        //public async Task<OtimizaSellerRes<Estoque>> RegisterAsync(int idCliente) 
        //{
        //    if(idCliente <= 0)
        //        throw new RequisicaoInvalidaException("ID do cliente está inválido!");

        //    bool isNull = await _repository.GetByIdClienteAsync(idCliente) == null? true: false;

        //    if (!isNull)
        //        throw new RequisicaoInvalidaException("Desculpe! Este cliente já possui um estoque.");

        //    Estoque newEstoque = new()
        //    {
        //        IdCliente = idCliente,
        //        DataCriacao = DateOnly.FromDateTime(DateTime.UtcNow)
        //    };

        //    await _repository.AddAsync(newEstoque);
            
        //    return OtimizaSellerRes<>.Sucesso(, "Estoque registrado com sucesso.");
        //}
 
        public async Task<OtimizaSellerRes<DetailsProdutoRes>> RegisterProdutoAsync(RegisterProdutoReq dto) 
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            if (dto.IdUsuario <= 0)
                throw new RequisicaoInvalidaException("ID de usuário está inválido!");

            if(dto.NomeProduto == null)
                throw new RequisicaoInvalidaException("O nome de produto é obrigatório!");

            if (string.IsNullOrWhiteSpace(dto.NomeProduto))
                throw new RequisicaoInvalidaException("É necessário preencher o nome produto!");

            string nomeProduto = dto.NomeProduto.Replace(@"[^a-zA-Z]", "").Trim().ToLower();

            bool isNull = await _repository.GetByNomeAsync(nomeProduto) == null ? true : false;

            if (!isNull)
                throw new RequisicaoInvalidaException("Desculpe! este produto já foi registrado ao estoque.");

            if (dto.QuantidadeAtual <= 0)
                throw new RequisicaoInvalidaException("É necessário preencher a quantidade atual!");

            if (dto.QuantidadeAtual > dto.QuantidadeMaxima)
                throw new RequisicaoInvalidaException("Quantidade atual não pode ser maior que a capacidade máxima!");

            if (dto.QuantidadeAtual < dto.QuantidadeMinima)
                throw new RequisicaoInvalidaException("A quantidade atual não pode ser menor que a capacidade mínima!");

            if (dto.QuantidadeMinima <= 0)
                throw new RequisicaoInvalidaException("É necessário preencher a capacidade mínina!");

            if (dto.QuantidadeMinima > dto.QuantidadeAtual)
                throw new RequisicaoInvalidaException("A capacidade mínima não pode ser maior que a quantidade atual!");

            if (dto.QuantidadeMinima > dto.QuantidadeMaxima)
                throw new RequisicaoInvalidaException("A capacidade mínima não pode ser maior que a capacidade máxima!");

            if (dto.QuantidadeMaxima <= 0)
                throw new RequisicaoInvalidaException("É necessário preencher a capacidade máxima!");

            if (dto.QuantidadeMaxima < dto.QuantidadeAtual)
                throw new RequisicaoInvalidaException("A capacidade máxima não pode ser menor que a quantidade atual!");

            if (dto.QuantidadeMaxima < dto.QuantidadeMinima)
                throw new RequisicaoInvalidaException("A capacidade máxima não pode ser menor que a capacidade mínima!");

            if (dto.QuantidadeAtual == dto.QuantidadeMinima && dto.QuantidadeMinima == dto.QuantidadeMaxima)
                throw new RequisicaoInvalidaException("A quantidade atual, capacidade mínima e máxima não podem ser iguais!");

            if (dto.CustoUnitario <= 0)
                throw new RequisicaoInvalidaException("É necessário preencher a capacidade máxima!");

            Produto produto = new()
            {
                IdEstoque = 1,
                NomeProduto = nomeProduto,
                DescricaoProduto = dto.DescricaoProduto?.Trim().ToLower(),
                CustoUnitario = dto.CustoUnitario,
                QuantidadeAtual = dto.QuantidadeAtual,
                QuantidadeMinima = dto.QuantidadeMinima,
                QuantidadeMaxima = dto.QuantidadeMaxima,
                Ativo = true,
                DataCriacao = DateOnly.FromDateTime(DateTime.UtcNow)
            };

            await _repository.AddProtudoAsync(produto);

            return OtimizaSellerRes<DetailsProdutoRes>.Sucesso(produto.ToResponse(), "Produto registrado com sucesso.");
        }

        //public async Task<OtimizaSellerRes<DetailsProdutoRes>> GetProdutoDetailsByIdsAsync(GetDetailsProdutoReq dto)
        //{
        //    if (dto == null)
        //        throw new ArgumentNullException(nameof(dto));

        //    if (dto.idUsuario <= 0)
        //        throw new RequisicaoInvalidaException("ID de usuário está inválido!");
        //    //Melhoria para buscar ID cliente pelo ID usúario. Também, verificação se o usuário e cliente existem.

        //    if (dto.IdProduto <= 0)
        //        throw new RequisiscaoInvalidaException("ID do produto está inválido!");

        //    Produto produto = await _repository.GetProdutosByIdAsync(dto.IdProduto);

        //}

        public async Task<OtimizaSellerRes<OtimizaSellerPageRes<DetailsProdutoRes>>> ListEstoqueAsync(GetDetailsEstoqueReq dto)
        {
            if (dto.IdUsuario <= 0)
                throw new RequisicaoInvalidaException("ID de usuário está inválido!");
            //Melhoria para buscar ID cliente pelo ID usúario. Também, verificação se o usuário e cliente existem.

            if (dto.PageNumber <= 0)
                throw new RequisicaoInvalidaException("Página inválida!");

            int pageSize = 5; //Fixo 
            int pageCount = await _repository.CountProdutosByIdAync(dto.IdUsuario); //Melhoria para estoque

            List<Produto> produtos = await _repository.GetProdutosByIdAsync(dto.IdUsuario, dto.PageNumber, pageSize);
            List<DetailsProdutoRes> estoque = produtos.Select(p => p.ToResponse()).ToList();


            OtimizaSellerPageRes<DetailsProdutoRes> pages = new()
            {
                Page = estoque,
                PageNumber = dto.PageNumber,
                PageSize = pageSize,
                PageCount = (int) Math.Ceiling(pageCount / (double) pageSize)
            };

            return OtimizaSellerRes<OtimizaSellerPageRes<DetailsProdutoRes>>.Sucesso(pages, "Estoque retornado com sucesso.");
        }

        public async Task<OtimizaSellerRes<DetailsProdutoRes>> UpdateProdutoDetailsAsync(UpdateDetailsProdutoReq dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            if (dto.IdProduto <= 0)
                throw new RequisicaoInvalidaException("ID de usuário está inválido!");

            bool isNull = await _repository.GetProdutoByIdAsync(dto.IdProduto) == null ? true : false;

            if (isNull)
                throw new NaoEncontradoException("Não foi possível encontrar um produto para este ID!");

            if (dto.NomeProduto == null)
                throw new RequisicaoInvalidaException("O nome de produto é obrigatório!");

            if (string.IsNullOrWhiteSpace(dto.NomeProduto))
                throw new RequisicaoInvalidaException("É necessário preencher o nome produto!");

            string nomeProduto = dto.NomeProduto.Replace(@"[^a-zA-Z]", "").Trim().ToLower();

            Produto? produtoByNome = await _repository.GetByNomeAsync(nomeProduto);

            if (produtoByNome != null)
                if (produtoByNome.IdProduto != dto.IdProduto)
                    throw new RequisicaoInvalidaException("Desculpe! este produto já foi registrado ao estoque.");
            
            if (dto.QuantidadeAtual <= 0)
                throw new RequisicaoInvalidaException("É necessário preencher a quantidade atual!");

            if (dto.QuantidadeAtual > dto.QuantidadeMaxima)
                throw new RequisicaoInvalidaException("Quantidade atual não pode ser maior que a capacidade máxima!");

            if (dto.QuantidadeAtual < dto.QuantidadeMinima)
                throw new RequisicaoInvalidaException("A quantidade atual não pode ser menor que a capacidade mínima!");

            if (dto.QuantidadeMinima <= 0)
                throw new RequisicaoInvalidaException("É necessário preencher a capacidade mínina!");

            if (dto.QuantidadeMinima > dto.QuantidadeAtual)
                throw new RequisicaoInvalidaException("A capacidade mínima não pode ser maior que a quantidade atual!");

            if (dto.QuantidadeMinima > dto.QuantidadeMaxima)
                throw new RequisicaoInvalidaException("A capacidade mínima não pode ser maior que a capacidade máxima!");

            if (dto.QuantidadeMaxima <= 0)
                throw new RequisicaoInvalidaException("É necessário preencher a capacidade máxima!");

            if (dto.QuantidadeMaxima < dto.QuantidadeAtual)
                throw new RequisicaoInvalidaException("A capacidade máxima não pode ser menor que a quantidade atual!");

            if (dto.QuantidadeMaxima < dto.QuantidadeMinima)
                throw new RequisicaoInvalidaException("A capacidade máxima não pode ser menor que a capacidade mínima!");

            if (dto.QuantidadeAtual == dto.QuantidadeMinima && dto.QuantidadeMinima == dto.QuantidadeMaxima)
                throw new RequisicaoInvalidaException("A quantidade atual, capacidade mínima e máxima não podem ser iguais!");

            if (dto.CustoUnitario <= 0)
                throw new RequisicaoInvalidaException("É necessário preencher a capacidade máxima!");

            Produto produto = new()
            {
                IdEstoque = 1,
                NomeProduto = nomeProduto,
                DescricaoProduto = dto.DescricaoProduto?.Trim().ToLower(),
                CustoUnitario = dto.CustoUnitario,
                QuantidadeAtual = dto.QuantidadeAtual,
                QuantidadeMinima = dto.QuantidadeMinima,
                QuantidadeMaxima = dto.QuantidadeMaxima,
                Ativo = dto.Ativo,
                DataUltimaAlteracao = DateTime.UtcNow
            };

            return OtimizaSellerRes<DetailsProdutoRes>.Sucesso(produto.ToResponse(), "Produto atualizado com sucesso.");
        }

        public async Task<OtimizaSellerRes<int>> RemoveProdutoAsync(int idProduto)
        {
            if (idProduto <= 0)
                throw new RequisicaoInvalidaException("ID de usuário está inválido!");
            //Melhoria para buscar ID cliente pelo ID usúario. Também, verificação se o usuário e cliente existem.

            bool isNull = await _repository.GetProdutoByIdAsync(idProduto) == null ? true : false;

            if (isNull)
                throw new NaoEncontradoException("Produto não encontrado para o ID informado!");

            await _repository.DeleteProdutoAsync(idProduto);

            return OtimizaSellerRes<int>.Sucesso(idProduto, "Produto removido com sucesso.");
        }
    }
}

