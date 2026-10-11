using ClosedXML.Excel;
using OtimizaSeller.API.Application.DTOs.Requests;
using OtimizaSeller.API.Application.DTOs.Res;
using OtimizaSeller.API.Application.DTOs.Responses;
using OtimizaSeller.API.Application.Services.Interface;
using OtimizaSeller.API.Domain.Entities;
using OtimizaSeller.API.Domain.Exceptions;
using OtimizaSeller.API.Extensions;
using OtimizaSeller.API.Infrastructure.Repositories.Interfaces;
using System.Xml;

namespace OtimizaSeller.API.Application.Services
{
    public class HistoricoVendasService : IHistoricoVendasService
    {
        private readonly IHistoricoVendasRepository _repository;

        public HistoricoVendasService(IHistoricoVendasRepository repository) 
        {
            _repository = repository;
        }

        public async Task<OtimizaSellerRes<List<DetailsHistoricoVendasRes>>> RegisterAsync(RegisterHistoricoVendasReq newHistoricoVenda)
        {
            if (newHistoricoVenda == null)
                throw new ArgumentNullException(nameof(Domain.Entities.HistoricoVendas));

            if (newHistoricoVenda.IdUsuario <= 0)
                throw new RequisicaoInvalidaException("ID de usuário(a) é obrigatório!");

            HistoricoVendasLote historicoVendasLote = new() 
            {
                IdCliente = 1,
                DataCriacao = DateOnly.FromDateTime(DateTime.UtcNow)
            };

            await _repository.AddBatchAsync(historicoVendasLote);

            List<HistoricoVendas> planilha = ReadPlanilha(newHistoricoVenda.Arquivo, historicoVendasLote.IdVendaLote);
            await _repository.AddAsync(planilha);

            List<HistoricoVendas?> detailsHistoricoVendas = await _repository.GetByIdAsync(historicoVendasLote.IdCliente, historicoVendasLote.IdVendaLote);
            List<DetailsHistoricoVendasRes> detailsHistoricosVendasRes = detailsHistoricoVendas.Select(h => h!.ToResponse()).ToList();

            return OtimizaSellerRes<List<DetailsHistoricoVendasRes>>.Sucesso(detailsHistoricosVendasRes, "Histórico de vendas registrado com sucesso.");
        }

        public async Task<OtimizaSellerRes<List<DetailsHistoricoVendasRes>>> GetDetailsByIdAsync(int idCliente)
        {
            if (idCliente == null || idCliente < 0)
                throw new RequisicaoInvalidaException("ID de venda é obrigatório!");

            List<HistoricoVendas?> historicosVendas = await _repository.GetByIdAsync(idCliente, 1);

            List<DetailsHistoricoVendasRes> detailsHistoricosVendasRes = historicosVendas.Select(h => h.ToResponse()).ToList();

            return OtimizaSellerRes<List<DetailsHistoricoVendasRes>>.Sucesso(detailsHistoricosVendasRes, "Histórico de vendas por cliente retornado com sucesso.");
        }

        public async Task RemoveAsync(int idCliente) 
        {
            if (idCliente == null || idCliente < 0)
                throw new RequisicaoInvalidaException("ID de venda é obrigatório!");

            await _repository.DeleteAsync(idCliente);
        }

        public List<HistoricoVendas> ReadPlanilha(IFormFile arquivo, int idVendaLote) 
        {
            using Stream stream = arquivo.OpenReadStream();

            XLWorkbook xls = new(stream);
            IXLWorksheet? planilha = xls.Worksheets.FirstOrDefault();
            int? totalLinhas = planilha?.Rows().Count();

            if (totalLinhas == null)
                throw new RequisicaoInvalidaException("É necessário preencher a planilha de histórico de vendas antes de realizar a importação.");

            List<HistoricoVendas> historicoVendas = new();

            for (int i = 2; i <= totalLinhas; i++) 
            {
                DateOnly dataVenda;

                if (DateTime.TryParse(planilha!.Cell($"A{i}").Value.ToString(), out DateTime dataHora))
                {
                    dataVenda = DateOnly.FromDateTime(dataHora);
                }
                else 
                {
                    dataVenda = default;
                }

                HistoricoVendas historicoVendasLinha = new()
                {
                    IdVendaLote = idVendaLote,
                    IdProduto = 1,
                    DataVenda = dataVenda,
                    QuantidadeVendida = int.Parse(planilha.Cell($"C{i}").Value.ToString()),
                    CustoUnitario = decimal.Parse(planilha.Cell($"D{i}").Value.ToString())
                };

                historicoVendas.Add(historicoVendasLinha);                
            }

            return historicoVendas;
        }
    }
}
