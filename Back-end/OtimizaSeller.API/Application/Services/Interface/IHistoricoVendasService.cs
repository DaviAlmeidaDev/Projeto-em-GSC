using OtimizaSeller.API.Application.DTOs.Requests;
using OtimizaSeller.API.Application.DTOs.Res;
using OtimizaSeller.API.Application.DTOs.Responses;

namespace OtimizaSeller.API.Application.Services.Interface
{
    public interface IHistoricoVendasService
    {
        public Task<OtimizaSellerRes<List<DetailsHistoricoVendasRes>>> RegisterAsync(RegisterHistoricoVendasReq newHistoricoVendas);
        public Task<OtimizaSellerRes<List<DetailsHistoricoVendasRes>>> GetDetailsByIdAsync(GetDetailsHistoricoVendasReq getHistoricoVendas);
        public Task<OtimizaSellerRes<List<DetailsHistoricoVendasLoteRes>>> GetAllBatchsDetailsByIdAsync(int idCliente);
        public Task RemoveAsync(GetDetailsHistoricoVendasReq removeHistoricoVendas);
    }
}
