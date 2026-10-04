using ClosedXML.Excel;
using OtimizaSeller.API.Application.DTOs.Requests;
using OtimizaSeller.API.Application.DTOs.Res;
using OtimizaSeller.API.Application.DTOs.Responses;
using OtimizaSeller.API.Domain.Entities;
using OtimizaSeller.API.Domain.Exceptions;
using OtimizaSeller.API.Extensions;
using OtimizaSeller.API.Infrastructure.Repositories.Interfaces;

namespace OtimizaSeller.API.Application.Services
{
    public class HistoricoVendaService
    {
        private readonly IHistoricoVendaRepository _repository;


        public async Task<OtimizaSellerRes<List<HistoricoVenda>>> RegisterAsync(RegisterHistoricoVendaReq HistoricoVenda)
        {
            if (HistoricoVenda == null)
                throw new ArgumentNullException(nameof(HistoricoVenda));

            if (HistoricoVenda.IdUsuario <= 0)
                throw new RequisicaoInvalidaException("ID de usuário(a) é obrigatório!");

            using Stream stream = HistoricoVenda.Planilha.OpenReadStream();

            XLWorkbook xls = new(stream);
            IXLWorksheet? planilha = xls.Worksheets.FirstOrDefault(ws => ws.Name == "A definir");

            return;
        }

        public async Task<OtimizaSellerRes<DetailsHistoricoVendaRes>> GetDetailsAsync(int idVenda)
        {
            if (idVenda == null || idVenda < 0)
                throw new RequisicaoInvalidaException("ID de venda é obrigatório!");

            HistoricoVenda? historicoVenda = await _repository.GetByIdAsync(idVenda);

            return OtimizaSellerRes<DetailsHistoricoVendaRes>.Sucesso(historicoVenda!.ToResponse(), "Histórico de venda retornado com sucesso.");
        }

        public async Task<OtimizaSellerRes<List<DetailsHistoricoVendaRes>>> ListAllAsync(int idCliente)
        {
            if (idCliente == null || idCliente < 0)
                throw new RequisicaoInvalidaException("ID de venda é obrigatório!");

            List<HistoricoVenda> historicosVendas = await _repository.GetAllAsync(idCliente);

            List<DetailsHistoricoVendaRes> detailsHistoricosVendasRes = historicosVendas.Select(h => h.ToResponse()).ToList();

            return OtimizaSellerRes<List<DetailsHistoricoVendaRes>>.Sucesso(detailsHistoricosVendasRes, "Histórico de vendas por cliente retornado com sucesso.");
        }

        public async Task RemoveAsync(int idCliente) 
        {
            if (idCliente == null || idCliente < 0)
                throw new RequisicaoInvalidaException("ID de venda é obrigatório!");

            await _repository.DeleteAsync(idCliente);
        }
    }
}
