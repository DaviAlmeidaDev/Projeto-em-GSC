using OtimizaSeller.API.Application.DTOs.Requests;
using OtimizaSeller.API.Application.DTOs.Res;
using OtimizaSeller.API.Application.DTOs.Responses;

namespace OtimizaSeller.API.Application.Services.Interface
{
    public interface IHistoricoVendasService
    {
        public Task<OtimizaSellerRes<List<DetailsHistoricoVendasRes>>> RegisterAsync(RegisterHistoricoVendasReq historicoVenda);
        public Task<OtimizaSellerRes<List<DetailsHistoricoVendasRes>>> GetDetailsAsync(int idCliente)
        public Task RemoveAsync(int idCliente);
    }
}
