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
    public class HistoricoVendasService : IHistoricoVendasService
    {
        private readonly IHistoricoVendasRepository _repository;

        public HistoricoVendasService(IHistoricoVendasRepository repository) 
        {
            _repository = repository;
        }

        public async Task<OtimizaSellerRes<List<DetailsHistoricoVendasRes>>> RegisterAsync(RegisterHistoricoVendasReq historicoVenda)
        {
            if (historicoVenda == null)
                throw new ArgumentNullException(nameof(Domain.Entities.HistoricoVendas));

            if (historicoVenda.IdUsuario <= 0)
                throw new RequisicaoInvalidaException("ID de usuário(a) é obrigatório!");

            using Stream stream = historicoVenda.Planilha.OpenReadStream();

            XLWorkbook xls = new(stream);
            IXLWorksheet? planilha = xls.Worksheets.FirstOrDefault();//(ws => ws.Name == "Vendas");
            int totalLinhas = planilha.Rows().Count();

            if (totalLinhas <= 0)
                throw new RequisicaoInvalidaException("Preencher a planilha de vendas é obrigatório!");

            List<HistoricoVendas> HistoricoVendas = new() { };
            

            for (int i = 2; i <= totalLinhas; i++)
            {
                DateOnly dataVenda;
                if (DateTime.TryParse(planilha.Cell($"A{i}").Value.ToString(), out DateTime dataHora))
                {
                    dataVenda = DateOnly.FromDateTime(dataHora);
                }
                else 
                {
                    dataVenda = default;
                }

                HistoricoVendas historicoVendaLinha = new()
                {
                    IdCliente = 1, //IdProduto fixado temporáriamente equanto o seu respctivo módulo não é desenvolvido.
                    IdProduto = 1, //IdProduto fixado temporáriamente equanto o seu respctivo módulo não é desenvolvido.
                    DataVenda = dataVenda,
                    QuantidadeVendida = int.Parse(planilha.Cell($"C{i}").Value.ToString()),
                    CustoUnitario = decimal.Parse(planilha.Cell($"D{i}").Value.ToString()),
                    DataCriacao = DateOnly.FromDateTime(DateTime.UtcNow)
                };

                HistoricoVendas.Add(historicoVendaLinha);
            }

            await _repository.AddAsync(HistoricoVendas);

            List<DetailsHistoricoVendasRes> detailsHistoricosVendasRes = HistoricoVendas.Select(h => h.ToResponse()).ToList();

            return OtimizaSellerRes<List<DetailsHistoricoVendasRes>>.Sucesso(detailsHistoricosVendasRes, "Histórico de vendas registrado com sucesso.");
        }

        public async Task<OtimizaSellerRes<List<DetailsHistoricoVendasRes>>> GetDetailsByIdAsync(int idCliente)
        {
            if (idCliente == null || idCliente < 0)
                throw new RequisicaoInvalidaException("ID de venda é obrigatório!");

            List<HistoricoVendas?> historicosVendas = await _repository.GetByIdAsync(idCliente);

            List<DetailsHistoricoVendasRes> detailsHistoricosVendasRes = historicosVendas.Select(h => h.ToResponse()).ToList();

            return OtimizaSellerRes<List<DetailsHistoricoVendasRes>>.Sucesso(detailsHistoricosVendasRes, "Histórico de vendas por cliente retornado com sucesso.");
        }

        public async Task RemoveAsync(int idCliente) 
        {
            if (idCliente == null || idCliente < 0)
                throw new RequisicaoInvalidaException("ID de venda é obrigatório!");

            await _repository.DeleteAsync(idCliente);
        }
    }
}
