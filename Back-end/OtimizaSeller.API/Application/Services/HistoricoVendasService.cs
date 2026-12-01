using ClosedXML.Excel;
using DocumentFormat.OpenXml.Wordprocessing;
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
        private readonly IUsuarioRepository _usuario;
        private readonly IEstoqueRepository _estoque;

        public HistoricoVendasService(IHistoricoVendasRepository repository, IUsuarioRepository usuario, IEstoqueRepository estoque)
        {
            _repository = repository;
            _usuario = usuario;
            _estoque = estoque;
        }

        public async Task<OtimizaSellerRes<PrevisaoCompletaRes>> GerarPrevisaoProdutoAsync(int idProduto)
        {
            if (idProduto <= 0)
                throw new RequisicaoInvalidaException("ID do produto é obrigatório!");

            var vendas = await _repository.GetAllVendasByProduto(idProduto);

            if (vendas == null || !vendas.Any(v => v != null))
                throw new NaoEncontradoException("Não foi possível localizar as vendas desse produto!");

            // Vendas agrupadas por dia
            var dadosNormais = vendas
                .Where(v => v != null)
                .GroupBy(v => v!.DataVenda)
                .OrderBy(g => g.Key)
                .Select(g => new PrevisaoByProdutoReq
                {
                    DataVenda = g.Key,
                    NumeroVenda = (int)g.Sum(x => x!.QuantidadeVendida)
                })
                .ToList();

            if (dadosNormais.Count < 2)
                throw new RequisicaoInvalidaException("São necessários pelo menos 2 dias distintos de vendas.");

            // Regressão linear (y = a + b * x), x = dias desde a primeira venda
            DateOnly dataInicial = dadosNormais[0].DataVenda;
            DateOnly ultimaData = dadosNormais[^1].DataVenda;

            var porDia = dadosNormais.ToDictionary(d => d.DataVenda, d => (double)d.NumeroVenda);
            int totalDias = ultimaData.DayNumber - dataInicial.DayNumber + 1;

            // Dias sem venda entram como 0
            var xs = Enumerable.Range(0, totalDias).Select(i => (double)i).ToArray();
            var ys = xs.Select(x => porDia.GetValueOrDefault(dataInicial.AddDays((int)x), 0d)).ToArray();

            double mediaX = xs.Average();
            double mediaY = ys.Average();

            double numerador = xs.Zip(ys, (x, y) => (x - mediaX) * (y - mediaY)).Sum();
            double denominador = xs.Sum(x => (x - mediaX) * (x - mediaX));

            double b = denominador != 0 ? numerador / denominador : 0;
            double a = mediaY - b * mediaX;

            // Próximos 7 dias
            var regressaoLinear = Enumerable.Range(1, 7)
                .Select(i => new PrevisaoByProdutoReq
                {
                    DataVenda = ultimaData.AddDays(i),
                    NumeroVenda = (int)Math.Max(0, Math.Round(a + b * (totalDias - 1 + i), MidpointRounding.AwayFromZero))
                })
                .ToList();

            return OtimizaSellerRes<PrevisaoCompletaRes>.Sucesso(
                new PrevisaoCompletaRes
                {
                    DadosNormais = dadosNormais,
                    RegressaoLinear = regressaoLinear
                },
                "Histórico e previsão de vendas gerados com sucesso.");
        }

        public async Task<OtimizaSellerRes<List<DetailsHistoricoVendasRes>>> RegisterAsync(RegisterHistoricoVendasReq dto)
        {
            if (dto == null)
                throw new ArgumentNullException(nameof(Domain.Entities.HistoricoVendas));

            if (dto.IdUsuario <= 0)
                throw new RequisicaoInvalidaException("ID de usuário está inválido!");

            Usuario? usuario = await _usuario.GetByIdAsync(dto.IdUsuario);


            if (usuario == null)
                throw new NaoEncontradoException("Não foi possível encontrar um usuário para este ID!");


            HistoricoVendasLote historicoVendasLote = new()
            {
                IdCliente = usuario.IdCliente,
                DataCriacao = DateOnly.FromDateTime(DateTime.UtcNow)
            };

            await _repository.AddBatchAsync(historicoVendasLote);

            Estoque? estoque = await _estoque.GetByIdClienteAsync(usuario.IdCliente);
            if (estoque == null)
                throw new NaoEncontradoException("Não foi possível encontrar um estoque para este ID!");

            List<HistoricoVendas> planilha = await ReadPlanilha(dto.Arquivo, historicoVendasLote.IdVendaLote, estoque.IdEstoque);
            await _repository.AddAsync(planilha);

            List<HistoricoVendas?> detailsHistoricoVendas = await _repository.GetByIdsAsync(historicoVendasLote.IdCliente, historicoVendasLote.IdVendaLote);
            List<DetailsHistoricoVendasRes> detailsHistoricosVendasRes = detailsHistoricoVendas.Select(h => h!.ToResponse()).ToList();

            return OtimizaSellerRes<List<DetailsHistoricoVendasRes>>.Sucesso(detailsHistoricosVendasRes, "Histórico de vendas registrado com sucesso.");
        }

        public async Task<OtimizaSellerRes<List<DetailsHistoricoVendasRes>>> GetDetailsByIdAsync(GetDetailsHistoricoVendasReq getHistoricoVendas)
        {
            if (getHistoricoVendas.IdVendaLote <= 0)
                throw new RequisicaoInvalidaException("ID de venda é obrigatório!");

            List<HistoricoVendas?> historicosVendas = await _repository.GetByIdsAsync(getHistoricoVendas.IdCliente, getHistoricoVendas.IdVendaLote);

            if (historicosVendas == null)
                throw new NaoEncontradoException("Não foi possível localizar histórico de vendas!");

            List<DetailsHistoricoVendasRes> detailsHistoricosVendasRes = historicosVendas.Select(h => h!.ToResponse()).ToList();

            return OtimizaSellerRes<List<DetailsHistoricoVendasRes>>.Sucesso(detailsHistoricosVendasRes, "Histórico de vendas retornado com sucesso.");
        }

        public async Task<OtimizaSellerRes<OtimizaSellerPageRes<DetailsHistoricoVendasLoteRes>>> GetAllBatchsDetailsAsync(GetAllBatchsDetailsReq dto)
        {
            if (dto.idUsuario <= 0)
                throw new RequisicaoInvalidaException("ID de cliente é obrigatório!");

            Usuario? usuario = await _usuario.GetByIdAsync(dto.idUsuario);

            if (usuario == null)
                throw new NaoEncontradoException("Não foi possível encontrar um usuário para este ID!");

            int pageSize = 3;

            List<HistoricoVendasLote?> historicosVendasLotes = await _repository.GetAllBatchsByIdAsync(usuario.IdCliente, dto.pageNumber, pageSize);

            if (historicosVendasLotes == null)
                throw new NaoEncontradoException("Ainda não foi realizado nehuma importação!");

            int pageCount = await _repository.CountBatchsByIdAsync(usuario.IdCliente);

            List<DetailsHistoricoVendasLoteRes> detailsHistoricosVendasLotesRes = historicosVendasLotes.Select(h => h!.ToResponse()).ToList();

            OtimizaSellerPageRes<DetailsHistoricoVendasLoteRes> pages = new()
            {
                Page = detailsHistoricosVendasLotesRes,
                PageNumber = dto.pageNumber,
                PageSize = pageSize,
                PageCount = (int)Math.Ceiling(pageCount / (double)pageSize)
            };

            return OtimizaSellerRes<OtimizaSellerPageRes<DetailsHistoricoVendasLoteRes>>.Sucesso(pages, "Importações de historico de vendas retornado com sucesso.");
        }

        public async Task RemoveAsync(int IdVendaLote)
        {
            if (IdVendaLote <= 0)
                throw new RequisicaoInvalidaException("ID de venda é obrigatório!");

            await _repository.DeleteAsync(IdVendaLote);

            //if (historicosVendas == null)
            //    throw new NaoEncontradoException("Não foi possível localizar histórico de vendas!");
        }

        public async Task<List<HistoricoVendas>> ReadPlanilha(IFormFile arquivo, int idVendaLote, int idEstoque)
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

                string nomeProduto = planilha.Cell($"B{i}").Value.ToString().ToLower().Trim();

                int idProduto;

                Produto produto = new()
                {
                    IdEstoque = idEstoque,
                    NomeProduto = nomeProduto,
                    CustoUnitario = decimal.Parse(planilha.Cell($"D{i}").Value.ToString()),
                    Ativo = true,
                    DataCriacao = DateOnly.FromDateTime(DateTime.UtcNow)
                };

                Produto? nomesAnterior = await _estoque.GetByNomeAsync(nomeProduto, idEstoque);


                if (!nomeProduto.Equals(nomesAnterior?.NomeProduto))
                {
                    await _estoque.AddProtudoAsync(produto);
                    idProduto = produto.IdProduto;
                }
                else 
                {
                    idProduto = nomesAnterior.IdProduto;

                }

                HistoricoVendas historicoVendasLinha = new()
                {
                    IdVendaLote = idVendaLote,
                    IdProduto = idProduto,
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
