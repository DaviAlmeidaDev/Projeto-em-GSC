using ClosedXML.Excel;
using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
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
                throw new RequisicaoInvalidaException("ID do produto está inválido!");

            List<HistoricoVendas?> vendasProduto = await _repository.GetAllVendasByProduto(idProduto);

            if (vendasProduto == null)
                throw new NaoEncontradoException("Não foi possível localizar histórico de vendas para este produto!");

            int x = 0;
            int y = 0;

            decimal b0 = 0m;
            decimal b1 = 0m;
            int vendasLinhasTotal = vendasProduto.Count;
            decimal funcaoCusto = 0m;
            decimal derivadaParcialB0 = 999m;
            decimal derivadaParcialB1 = 999m;
            decimal taxaAprendizado = 0.001m;

            List<PrevisaoByProdutoReq> vendas = vendasProduto
            .Where(v => v != null)
            .OrderBy(v => v!.DataVenda)
            .Select((v, idx) => new PrevisaoByProdutoReq()
            {
                IdTemp = idx + 1,
                DataVenda = v!.DataVenda,
                NumeroVenda = v.QuantidadeVendida
            })
            .ToList();

            for (int i = 1; Math.Abs(derivadaParcialB0) > 0.0001m || Math.Abs(derivadaParcialB1) > 0.0001m; i++)
            {
                i = 1;
                funcaoCusto = 0m;
                derivadaParcialB0 = 0m;
                derivadaParcialB1 = 0m;

                while (i <= vendasLinhasTotal)
                {
                    x = i;
                    y = vendas.Where(v => v.IdTemp == i).Select(v => v.NumeroVenda).FirstOrDefault();
                    decimal erro = y - (b0 + b1 * x);
                    funcaoCusto += erro * erro;
                    derivadaParcialB0 += -2m * erro;
                    derivadaParcialB1 += -2m * x * erro;

                    i++;
                }

                funcaoCusto = funcaoCusto / 2m;
                derivadaParcialB0 = derivadaParcialB0 / 2m;
                derivadaParcialB1 = derivadaParcialB1 / 2m;
                b0 = b0 - (taxaAprendizado * derivadaParcialB0);
                b1 = b1 - (taxaAprendizado * derivadaParcialB1);
            }

            List<PrevisaoByProdutoReq> regressaoLinear = new();

            int ultimoId = vendas.Select(v => v.IdTemp).Max();
            int semanaResultado = ultimoId + 7;
            int j = 1;

            while (ultimoId < semanaResultado)
            {
                PrevisaoByProdutoReq regressaoLinearTemp = new()
                {
                    DataVenda = vendasProduto.Select(v => v.DataVenda.AddDays(j)).Max(),
                    NumeroVenda = (int)Math.Round(b0 + b1 * ultimoId, MidpointRounding.AwayFromZero)
                };
             
                regressaoLinear.Add(regressaoLinearTemp);
                ultimoId++;
                j++;
            }
            
            PrevisaoCompletaRes previsaoTeste = new()
            {
                DadosNormais = vendas,
                RegressaoLinear = regressaoLinear
            };

            return OtimizaSellerRes<PrevisaoCompletaRes>.Sucesso(previsaoTeste, "Previsão de vendas retornada com sucesso");
        }

        public async Task<OtimizaSellerRes<List<DetailsHistoricoVendasRes>>> RegisterAsync(RegisterHistoricoVendasReq dto)
        {
            Usuario? usuario = await _usuario.GetByIdAsync(dto.IdUsuario);

            if (dto == null)
                throw new ArgumentNullException(nameof(Domain.Entities.HistoricoVendas));

            if (dto.IdUsuario <= 0)
                throw new RequisicaoInvalidaException("ID de usuário está inválido!");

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

            List<HistoricoVendas> planilha = await PlanilhaParaHistoricoVendas(dto.Arquivo, historicoVendasLote.IdVendaLote, estoque.IdEstoque);
            await _repository.AddAsync(planilha);

            List<HistoricoVendas?> detailsHistoricoVendas = await _repository.GetAllByIdAsync(historicoVendasLote.IdVendaLote);
            List<DetailsHistoricoVendasRes> detailsHistoricosVendasRes = detailsHistoricoVendas.Select(h => h!.ToResponse()).ToList();

            return OtimizaSellerRes<List<DetailsHistoricoVendasRes>>.Sucesso(detailsHistoricosVendasRes, "Histórico de vendas registrado com sucesso.");
        }

        public async Task<OtimizaSellerRes<OtimizaSellerPageRes<DetailsVendaRes>>> GetDetailsAllVendasByIdAsync(GetDetailsVendaReq dto) 
        {
            if (dto.IdUsuario <= 0)
                throw new RequisicaoInvalidaException("ID de usuário está inválido!");

            if (dto.PageNumber <= 0)
                throw new RequisicaoInvalidaException("Página inválida!");

            Usuario? usuario = await _usuario.GetByIdAsync(dto.IdUsuario);

            if (usuario == null)
                throw new RequisicaoInvalidaException("Não foi possível encontrar um usuário para este ID!!");


            int pageSize = 8; //Fixo 
            int pageCount = await _repository.CountVendaByIdAync(usuario.IdCliente);

            List<HistoricoVendas?> historicosVendas = await _repository.GetAllByIdClienteAsync(usuario.IdCliente, dto.PageNumber, pageSize);

            if (historicosVendas == null)
                throw new NaoEncontradoException("Não foi possível localizar histórico de vendas!");

            List<DetailsVendaRes> detailsVendas = historicosVendas.Select(h => h!.ToResponseVendas()).ToList();


            OtimizaSellerPageRes<DetailsVendaRes> pages = new()
            {
                Page = detailsVendas,
                PageNumber = dto.PageNumber,
                PageSize = pageSize,
                PageCount = (int)Math.Ceiling(pageCount / (double)pageSize)
            };

            return OtimizaSellerRes<OtimizaSellerPageRes<DetailsVendaRes>>.Sucesso(pages, "Histórico de vendas retornado com sucesso.");

        }

        public async Task<OtimizaSellerRes<List<DetailsHistoricoVendasRes>>> GetDetailsByIdAsync(GetDetailsHistoricoVendasReq getHistoricoVendas)
        {
            if (getHistoricoVendas.IdVendaLote <= 0)
                throw new RequisicaoInvalidaException("ID de venda é obrigatório!");

            List<HistoricoVendas?> historicosVendas = await _repository.GetAllByIdAsync(getHistoricoVendas.IdVendaLote);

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

        public async Task<OtimizaSellerRes<int>> RemoveAsync(int idVendaLote)
        {
           List<HistoricoVendas?> vendas  = await _repository.GetAllByIdAsync(idVendaLote);
            
            if (vendas == null)
                throw new NaoEncontradoException("Não foi possível localizar histórico de vendas!");

            if (idVendaLote <= 0)
                throw new RequisicaoInvalidaException("ID de venda é obrigatório!");

            List<int> produtosIds = vendas.Select(p => p.IdProduto).ToList();

            await _repository.DeleteAsync(idVendaLote, produtosIds);

            return OtimizaSellerRes<int>.Sucesso(idVendaLote, "Lote excluído com sucesso!");
        }

        private async Task<List<HistoricoVendas>> PlanilhaParaHistoricoVendas(IFormFile arquivo, int idVendaLote, int idEstoque)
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
                string nomeProduto;
                DateOnly dataVenda;
                int idProduto;

                if (DateTime.TryParse(planilha!.Cell($"A{i}").Value.ToString(), out DateTime dataHora))
                {
                    dataVenda = DateOnly.FromDateTime(dataHora);
                }
                else
                {
                    dataVenda = default;
                }

                nomeProduto = planilha.Cell($"B{i}").Value.ToString().ToLower().Trim();
                Produto? produtoExiste = await _estoque.GetByNomeAsync(nomeProduto, idEstoque);

                if (produtoExiste == null)
                {
                    Produto produto = new()
                    {
                        IdEstoque = idEstoque,
                        NomeProduto = nomeProduto,
                        CustoUnitario = decimal.Parse(planilha.Cell($"D{i}").Value.ToString()),
                        Ativo = true,
                        DataCriacao = DateOnly.FromDateTime(DateTime.UtcNow)
                    };

                    await _estoque.AddProtudoAsync(produto);
                    idProduto = produto.IdProduto;
                }
                else 
                {
                    idProduto = produtoExiste.IdProduto;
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
