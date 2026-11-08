using OtimizaSeller.API.Application.DTOs.Requests;
using OtimizaSeller.API.Application.DTOs.Res;
using OtimizaSeller.API.Application.DTOs.Responses;
using OtimizaSeller.API.Domain.Entities;

namespace OtimizaSeller.API.Application.Services.Interface
{
    public interface IEstoqueService
    {
        public Task<OtimizaSellerRes<DetailsProdutoRes>> RegisterProdutoAsync(RegisterProdutoReq dto);
        //public Task<OtimizaSellerRes<DetailsProdutoRes>> GetProdutoDetailsByIdsAsync(GetDetailsProdutoReq dto);
        public Task<OtimizaSellerRes<OtimizaSellerPageRes<DetailsProdutoRes>>> ListEstoqueAsync(GetDetailsEstoqueReq dto);
        public Task<OtimizaSellerRes<DetailsProdutoRes>> UpdateProdutoDetailsAsync(UpdateDetailsProdutoReq dto);
        public Task<OtimizaSellerRes<int>> RemoveProdutoAsync(int idProduto);
    }
}
