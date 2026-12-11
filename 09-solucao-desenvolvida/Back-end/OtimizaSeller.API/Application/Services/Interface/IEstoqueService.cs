using OtimizaSeller.API.Application.DTOs.Requests;
using OtimizaSeller.API.Application.DTOs.Res;
using OtimizaSeller.API.Application.DTOs.Responses;
using OtimizaSeller.API.Domain.Entities;

namespace OtimizaSeller.API.Application.Services.Interface
{
    public interface IEstoqueService
    {
        public Task<OtimizaSellerRes<DetailsProdutoRes>> RegisterProdutoAsync(RegisterProdutoReq dto);
        public Task<OtimizaSellerRes<DetailsProdutoRes>> GetProdutoDetailsByIdAsync(int idProduto);
        public Task<OtimizaSellerRes<List<Produto>>> GetAllProdutosByEstoqueAsync(int idUsuario);

        public Task<OtimizaSellerRes<OtimizaSellerPageRes<DetailsProdutoRes>>> ListEstoqueAsync(GetDetailsEstoqueReq dto);
        public Task<OtimizaSellerRes<DetailsProdutoRes>> UpdateProdutoDetailsAsync(DetailsProdutoRes dto);
        public Task<OtimizaSellerRes<int>> RemoveProdutoAsync(int idProduto);
    }
}
