using OtimizaSeller.API.Application.DTOs.Requests;
using OtimizaSeller.API.Application.DTOs.Res;
using OtimizaSeller.API.Application.DTOs.Responses;
using OtimizaSeller.API.Application.Services.Interface;
using OtimizaSeller.API.Domain.Entities;
using OtimizaSeller.API.Domain.Exceptions;
using OtimizaSeller.API.Extensions;
using OtimizaSeller.API.Infrastructure.Repositories.Interfaces;

namespace OtimizaSeller.API.Application.Services
{
    public class EstoqueService //: IEstoqueProdutoService
    {
        private readonly IEstoqueProdutosRepository _repository;
        private readonly IEstoqueRepository _estoqueRepository;
        //private readonly IProdutoRepository _produtoRepository;
        //public EstoqueService(IEstoqueProdutosRepository repository, IEstoqueRepository estoqueRepository)
        ////IProdutoRepository produtoRepository)
        //{
        //    _repository = repository;
        //    _estoqueRepository = estoqueRepository;
        //    //_produtoRepository = produtoRepository;
        //}
        //public async Task<OtimizaSellerRes<List<EstoqueProdutos>>> GetAllAsync()
        //{
        //    var estoqueProdutos = await _repository.GetAllAsync();
        //    return OtimizaSellerRes<List<EstoqueProdutos>>.Sucesso(estoqueProdutos, "Sucesso");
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
        //}
        //public async Task<OtimizaSellerRes<List<DetailsEstoqueProdutosRes>>> RegisterAsync(RegisterEstoqueProdutoReq request)
        //{
        //    if (request == null)
        //        throw new ArgumentNullException(nameof(Domain.Entities.EstoqueProdutos));

        //    if (request.IdEstoque <= 0 || request.IdProduto <= 0)
        //    {
        //        throw new RequisicaoInvalidaException(
        //            "ID do produto/estoque é obrigatório!");
        //    }
        //    if (request.QuantidadeAtual < 0 || request.QuantidadeMinima < 0 || request.QuantidadeMaxima < 0)
        //    {
        //        throw new RequisicaoInvalidaException(
        //            "As quantidades não podem ser negativas.");
        //    }
        //    if (request.QuantidadeMinima > request.QuantidadeMaxima)
        //    {
        //        throw new RequisicaoInvalidaException(
        //            "A quantidade mínima não pode ser maior que a máxima.");
        //    }
        //    if (request.QuantidadeAtual > request.QuantidadeMaxima)
        //    {
        //        throw new RequisicaoInvalidaException(
        //            "A quantidade atual não pode ultrapassar a máxima.");
        //    }
        //    if (request.CustoUnitario < 0)
        //    {
        //        throw new RequisicaoInvalidaException(
        //            "O custo unitário não pode ser negativo.");
        //    }
        //    var isNull = await _estoqueRepository.GetByIdAsync(request.IdEstoque) == null ? true : false;

        //    if (isNull == false)
        //    {
        //        throw new RequisicaoInvalidaException("Estoque já existe.");
        //    }

        //    EstoqueProdutos estoqueProdutos = new EstoqueProdutos
        //    {
        //        IdEstoqueProdutos = request.IdEstoqueProdutos,
        //        IdEstoque = request.IdEstoque,
        //        IdProduto = request.IdProduto,
        //        DataCriacao = DateOnly.FromDateTime(DateTime.Now),
        //        QuantidadeAtual = request.QuantidadeAtual,
        //        QuantidadeMinima = request.QuantidadeMinima,
        //        QuantidadeMaxima = request.QuantidadeMaxima,
        //        CustoUnitario = request.CustoUnitario,
        //        DataUltimaAtualizacao = DateTime.UtcNow
        //    };
        //    Estoque estoque = new Estoque
        //    {
        //        IdCliente = 1
        //    };

        //    await _repository.AddBatchAsync(estoque);
        //    await _repository.AddAsync(estoqueProdutos);

        //    List<EstoqueProdutos?> detailsEstoqueProdutos = await _repository.GetByIdsAsync(estoqueProdutos.IdEstoque, estoque.IdCliente);
        //    List<DetailsEstoqueProdutosRes> detailsEstoqueProdutosRes = detailsEstoqueProdutos.Select(h => h!.ToResponse()).ToList();
        //    return OtimizaSellerRes<List<DetailsEstoqueProdutosRes>>.Sucesso(detailsEstoqueProdutosRes, "Produtos do estoque registrado com sucesso.");
        //}
        //public async Task RemoveAsync(GetDetailsEstoqueProdutosReq removeEstoqueProduto)
        //{
        //    if (removeEstoqueProduto.IdEstoqueProdutos <= 0)
        //        throw new RequisicaoInvalidaException("ID Estoque - Produto é obrigatório!");

        //    await _repository.DeleteAsync(removeEstoqueProduto.IdEstoque, removeEstoqueProduto.IdCliente);
        //}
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

