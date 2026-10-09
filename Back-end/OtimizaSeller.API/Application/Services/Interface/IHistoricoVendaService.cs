using OtimizaSeller.API.Application.DTOs.Requests;
using OtimizaSeller.API.Application.DTOs.Res;
using OtimizaSeller.API.Application.DTOs.Responses;

namespace OtimizaSeller.API.Application.Services.Interface
{
    public interface IHistoricoVendaService
    {
        public Task<OtimizaSellerRes<List<DetailsHistoricoVendaRes>>> RegisterAsync(RegisterHistoricoVendaReq historicoVenda);
        public Task<OtimizaSellerRes<DetailsHistoricoVendaRes>> GetDetailsAsync(int idVenda);
        public Task<OtimizaSellerRes<List<DetailsHistoricoVendaRes>>> ListAllAsync(int idCliente);
        public Task RemoveAsync(int idCliente);
    }
}
