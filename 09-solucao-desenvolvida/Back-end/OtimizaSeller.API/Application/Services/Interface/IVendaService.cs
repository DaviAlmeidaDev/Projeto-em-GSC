using OtimizaSeller.API.Application.DTOs.Requests;
using OtimizaSeller.API.Application.DTOs.Res;
using OtimizaSeller.API.Application.DTOs.Responses;
using System.ComponentModel;

namespace OtimizaSeller.API.Application.Services.Interface
{
    public interface IVendaService
    {
        public Task<OtimizaSellerRes<DetailsVendaRes?>> GetByIdAsync(int id);
        public Task<OtimizaSellerRes<IEnumerable<DetailsVendaRes>>> GetByAllAsync();
        public Task<OtimizaSellerRes<IEnumerable<DetailsVendaRes?>>> GetByProdutoAsync(int idProduto);
        public Task<OtimizaSellerRes<DetailsVendaRes>> RegisterAsync(RegisterVendaReq request);
        public Task<OtimizaSellerRes<DetailsVendaRes>> UpdateAsync(int id, UpdateVendaReq request);
        public Task RemoverAsync(int id);
    }
}