using ClosedXML.Excel;
using OtimizaSeller.API.Application.DTOs.Requests;
using OtimizaSeller.API.Application.DTOs.Res;
using OtimizaSeller.API.Application.DTOs.Responses;
using OtimizaSeller.API.Application.Services.Interface;
using OtimizaSeller.API.Domain.Entities;
using OtimizaSeller.API.Domain.Exceptions;
using OtimizaSeller.API.Extensions;
using OtimizaSeller.API.Infrastructure.Repositories.Interfaces;

namespace OtimizaSeller.API.Application.Services
{
    public class HistoricoVendaService : IHistoricoVendaService
    {
        private readonly IHistoricoVendaRepository _repository;


        public async Task<OtimizaSellerRes<List<DetailsHistoricoVendaRes>>> RegisterAsync(RegisterHistoricoVendaReq historicoVenda)
        {
            if (historicoVenda == null)
                throw new ArgumentNullException(nameof(HistoricoVenda));

            if (historicoVenda.IdUsuario <= 0)
                throw new RequisicaoInvalidaException("ID de usuário(a) é obrigatório!");

            using Stream stream = historicoVenda.Planilha.OpenReadStream();

            XLWorkbook xls = new(stream);
            IXLWorksheet? planilha = xls.Worksheets.FirstOrDefault(ws => ws.Name == "Vendas");
            int totalLinhas = planilha.Rows().Count();

            if (totalLinhas <= 0)
                throw new RequisicaoInvalidaException("Preencher a planilha de vendas é obrigatório!");

            List<HistoricoVenda> HistoricoVendas = new() { };
            

            for (int i = 2; i <= totalLinhas; i++)
            {
                HistoricoVenda historicoVendaLinha = new()
                {
                    IdCliente = 1, //IdProduto fixado temporáriamente equanto o seu respctivo módulo não é desenvolvido.
                    IdProduto = 1, //IdProduto fixado temporáriamente equanto o seu respctivo módulo não é desenvolvido.
                    DataVenda = DateOnly.Parse(planilha.Cell($"A{i}").Value.ToString()),
                    QuantidadeVendida = int.Parse(planilha.Cell($"C{i}").Value.ToString()),
                    CustoUnitario = decimal.Parse(planilha.Cell($"D{i}").Value.ToString()),
                    DataCriacao = DateOnly.FromDateTime(DateTime.UtcNow)
                };

                HistoricoVendas.Add(historicoVendaLinha);
            }

            await _repository.AddAsync(HistoricoVendas);

            List<DetailsHistoricoVendaRes> detailsHistoricosVendasRes = HistoricoVendas.Select(h => h.ToResponse()).ToList();

            return OtimizaSellerRes<List<DetailsHistoricoVendaRes>>.Sucesso(detailsHistoricosVendasRes, "Histórico de vendas registrado com sucesso.");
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
