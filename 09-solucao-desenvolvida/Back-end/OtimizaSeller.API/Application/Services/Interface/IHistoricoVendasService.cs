using OtimizaSeller.API.Application.DTOs.Requests;
using OtimizaSeller.API.Application.DTOs.Res;
using OtimizaSeller.API.Application.DTOs.Responses;

namespace OtimizaSeller.API.Application.Services.Interface
{
    public interface IHistoricoVendasService
    {
        public Task<OtimizaSellerRes<PrevisaoCompletaRes>> GerarPrevisaoProdutoAsync(int idProduto);
        public Task<OtimizaSellerRes<List<DetailsHistoricoVendasRes>>> RegisterAsync(RegisterHistoricoVendasReq newHistoricoVendas);
        public Task<OtimizaSellerRes<List<DetailsHistoricoVendasRes>>> GetDetailsByIdAsync(GetDetailsHistoricoVendasReq getHistoricoVendas);
        public Task<OtimizaSellerRes<OtimizaSellerPageRes<DetailsVendaRes>>> GetDetailsAllVendasByIdAsync(GetDetailsVendaReq dto);
        public Task<OtimizaSellerRes<OtimizaSellerPageRes<DetailsHistoricoVendasLoteRes>>> GetAllBatchsDetailsAsync(GetAllBatchsDetailsReq dto);
        public Task<OtimizaSellerRes<int>> RemoveAsync(int idVendaLote);
    }
}
