using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.VariantTypes;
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
        private readonly IUsuarioRepository _usuario;

        public EstoqueService(IEstoqueRepository repository, IUsuarioRepository usuario)
        {
            _repository = repository;
            _usuario = usuario;
        }

        public async Task<OtimizaSellerRes<DetailsProdutoRes>> RegisterProdutoAsync(RegisterProdutoReq dto)
        {
            Usuario? usuario = await _usuario.GetByIdAsync(dto.IdUsuario);

            Estoque? estoque = await _repository.GetByIdClienteAsync(usuario.IdCliente);


            if (dto == null)
                throw new ArgumentNullException(nameof(dto));

            if (dto.IdUsuario <= 0)
                throw new RequisicaoInvalidaException("ID de usuário está inválido!");

            if(dto.NomeProduto == null)
                throw new RequisicaoInvalidaException("O nome de produto é obrigatório!");

            if (string.IsNullOrWhiteSpace(dto.NomeProduto))
                throw new RequisicaoInvalidaException("É necessário preencher o nome produto!");

            string nomeProduto = dto.NomeProduto.Replace(@"[^a-zA-Z]", "").Trim().ToLower();

            bool isNull = await _repository.GetByNomeAsync(nomeProduto, estoque.IdEstoque) == null ? true : false;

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


            if (usuario == null)
                throw new NaoEncontradoException("Não foi possível encontrar um usuário para este ID!");

            
            if (estoque == null)
                throw new NaoEncontradoException("Não foi possível encontrar estoque para este ID!");

            Produto produto = new()
            {
                IdEstoque = estoque.IdEstoque,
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

        public async Task<OtimizaSellerRes<List<Produto>>> GetAllProdutosByEstoqueAsync(int idUsuario)
        {

            if (idUsuario <= 0)
                throw new RequisicaoInvalidaException("ID de usuário está inválido!");

            Usuario? usuario = await _usuario.GetByIdAsync(idUsuario);

            if (usuario == null)
                throw new NaoEncontradoException("Não foi possível encontrar um usuário para este ID!");

            Estoque? estoque = await _repository.GetByIdClienteAsync(usuario.IdCliente);

            if (estoque == null)
                throw new NaoEncontradoException("Não foi possível encontrar um estoque para este ID!");

            List<Produto>? produtos = await _repository.GetAllProdutosByEstoque(estoque.IdEstoque);

            if (produtos == null)
                throw new NaoEncontradoException("Não foi possível encontrar um produto para este ID!");

            return OtimizaSellerRes<List<Produto>>.Sucesso(produtos, "Produto retornado com sucesso!");
        }

        public async Task<OtimizaSellerRes<DetailsProdutoRes>> GetProdutoDetailsByIdAsync(int idProduto)
        {
            
            if (idProduto<= 0)
                throw new RequisicaoInvalidaException("ID do produto está inválido!");
            //Melhoria para buscar ID cliente pelo ID usúario. Também, verificação se o usuário e cliente existem.

            Produto? produto = await _repository.GetProdutoByIdAsync(idProduto);

            if (produto == null)
                throw new NaoEncontradoException("Não foi possível encontrar um produto para este ID!");

            return OtimizaSellerRes<DetailsProdutoRes>.Sucesso(produto.ToResponse(), "Produto retornado com sucesso!");
        }

        public async Task<OtimizaSellerRes<OtimizaSellerPageRes<DetailsProdutoRes>>> ListEstoqueAsync(GetDetailsEstoqueReq dto)
        {
            if (dto.IdUsuario <= 0)
                throw new RequisicaoInvalidaException("ID de usuário está inválido!");

            if (dto.PageNumber <= 0)
                throw new RequisicaoInvalidaException("Página inválida!");

            int pageSize = 8; //Fixo 
            int pageCount = await _repository.CountProdutosByIdAync(dto.IdUsuario); 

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

        public async Task<OtimizaSellerRes<DetailsProdutoRes>> UpdateProdutoDetailsAsync(DetailsProdutoRes dto)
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

            //Produto? produtoByNome = await _repository.GetByNomeAsync(nomeProduto);

            //if (produtoByNome != null)
            //    if (produtoByNome.IdProduto != dto.IdProduto)
            //        throw new RequisicaoInvalidaException("Desculpe! este produto já foi registrado ao estoque.");
            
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
                IdProduto = dto.IdProduto,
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

            await _repository.UpdateProdutoAsync(produto);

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

            bool checkIf = await _repository.CheckProdutosVendaByIdAync(idProduto);
            
            if (checkIf)
                throw new NaoEncontradoException("Desculpe! Não é possível excluir este produto, pois ele está sendo representado no histórico de vendas.");

            await _repository.DeleteProdutoAsync(idProduto);

            return OtimizaSellerRes<int>.Sucesso(idProduto, "Produto removido com sucesso.");
        }
    }
}