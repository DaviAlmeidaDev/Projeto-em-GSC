using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using OtimizaSeller.API.Application.DTOs.Requests;
using OtimizaSeller.API.Application.DTOs.Responses;
using OtimizaSeller.API.Domain.Entities;
using OtimizaSeller.API.Domain.Exceptions;
using OtimizaSeller.API.Infrastructure.Context;
using OtimizaSeller.API.Infrastructure.Repositories.Interfaces;

namespace OtimizaSeller.API.Infrastructure.Repositories
{
    public class HistoricoVendaRepository : IHistoricoVendaRepository
    {
        public readonly OtimizaSellerDbContext _repository;

        public HistoricoVendaRepository(OtimizaSellerDbContext repository) 
        {
            _repository = repository;
        }

        public async Task AddAsync(HistoricoVenda historicoVenda)
        {
            await _repository.HistoricosVendas.AddAsync(historicoVenda);
        }

        public async Task<HistoricoVenda?> GetByIdAsync(int idVenda) 
        {
            HistoricoVenda? resultado = await (from historicoVenda in _repository.HistoricosVendas
                                               .Include(v => v.Produto).AsNoTracking()
                                               where historicoVenda.IdVenda == idVenda
                                               select historicoVenda).
                                               FirstOrDefaultAsync();

            return resultado;
        }

        public async Task<List<HistoricoVenda>> GetAllAsync(int idCliente) 
        {
            List<HistoricoVenda> resultados = await (from historicoVenda in _repository.HistoricosVendas
                                                     .Include(v => v.Produto).AsNoTracking()
                                                     where historicoVenda.IdCliente == idCliente
                                                     select historicoVenda).ToListAsync();

            return resultados;
        }

        public async Task DeleteAsync(int idVenda) 
        {
            await _repository.HistoricosVendas.Where(historicoVenda => historicoVenda.IdVenda == idVenda)
                .ExecuteDeleteAsync();
        }

        //public async Task<OtimizaSellerResponse<List<HistoricoVenda>>> RegisterAsync(RegisterHistoricoVendaReq HistoricoVenda) 
        //{
        //    if (HistoricoVenda == null)
        //        throw new ArgumentNullException(nameof(HistoricoVenda));

        //    if (HistoricoVenda.IdUsuario <= 0)
        //        throw new RequisicaoInvalidaException("ID de usuário(a) é obrigatório!");

        //    using Stream stream = HistoricoVenda.Planilha.OpenReadStream();

        //    XLWorkbook xls = new(stream);
        //    IXLWorksheet? planilha = xls.Worksheets.FirstOrDefault(ws => ws.Name == "A definir");

        //    return;
        //}

        //public async Task<OtimizaSellerResponse<HistoricoVenda>> GetDetails(int? idVenda) 
        //{
        //    if (idVenda == null || idVenda < 0)
        //        throw new RequisicaoInvalidaException("ID de venda é obrigatório!");

        //    HistoricoVenda historicoVenda = _repository.GetByIdAsync(idVenda);


        //    return;
        //}
    }
}
