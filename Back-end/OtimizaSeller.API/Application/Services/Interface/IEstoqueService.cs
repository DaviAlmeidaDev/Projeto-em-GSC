using OtimizaSeller.API.Application.DTOs.Requests;
using OtimizaSeller.API.Application.DTOs.Res;
using OtimizaSeller.API.Application.DTOs.Responses;
using OtimizaSeller.API.Domain.Entities;

namespace OtimizaSeller.API.Application.Services.Interface
{
    public interface IEstoqueService
    {
        public Task<OtimizaSellerRes<List<DetailsEstoqueRes>>> RegisterProdutoAsync(RegisterProdutoReq dto);
        public Task<OtimizaSellerRes<List<DetailsEstoqueRes>>> ListByClienteIdAsync(int idUsuario);


    }
}
