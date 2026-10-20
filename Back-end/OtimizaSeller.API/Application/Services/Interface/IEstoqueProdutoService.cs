using OtimizaSeller.API.Application.DTOs.Requests;
using OtimizaSeller.API.Application.DTOs.Res;
using OtimizaSeller.API.Application.DTOs.Responses;
using OtimizaSeller.API.Domain.Entities;

namespace OtimizaSeller.API.Application.Services.Interface
{
    public interface IEstoqueProdutoService
    {
        public Task<OtimizaSellerRes<List<EstoqueProdutos>>> GetAllAsync();
        public Task<OtimizaSellerRes<EstoqueProdutos>> GetDetailsByIdAsync(DetailsEstoqueProdutosRes idEstoqueProdutos);
        public Task<OtimizaSellerRes<List<DetailsEstoqueProdutosRes>>> RegisterAsync(RegisterEstoqueProdutoReq newEstoqueProdutos);
        public Task RemoveAsync(GetDetailsEstoqueProdutosReq removeEstoqueProduto);

    }
}
