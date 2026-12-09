using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OtimizaSeller.API.Application.DTOs.Requests;
using OtimizaSeller.API.Application.DTOs.Res;
using OtimizaSeller.API.Application.DTOs.Responses;
using OtimizaSeller.API.Application.Services.Interface;
using System.Security.Claims;

namespace OtimizaSeller.API.Controllers
{
    [Route("api/historicovenda")]
    [ApiController]
    public class HistoricoVendasController : ControllerBase
    {
        private readonly IHistoricoVendasService _service;

        public HistoricoVendasController(IHistoricoVendasService service) => _service = service;

        [HttpGet("previsao")]
        [Authorize]
        public async Task<ActionResult> GerarPrevisaoProduto([FromQuery] int idProduto)
        {
            OtimizaSellerRes<PrevisaoCompletaRes> resultado = await _service.GerarPrevisaoProdutoAsync(idProduto);
            return Ok(resultado);
        }

        [HttpPost("importar")]
        [Authorize]
        public async Task<ActionResult> Register(RegisterHistoricoVendasReq request)
        {
            int idUsuarioClaim = int.Parse(User.FindFirstValue("idUsuario")!);

            request.IdUsuario = idUsuarioClaim;

            OtimizaSellerRes<List<DetailsHistoricoVendasRes>> resultado = await _service.RegisterAsync(request);

            return Ok(resultado);
        }

        [HttpGet()]
        [Authorize]
        public async Task<ActionResult> GetDetailsByIds(GetDetailsHistoricoVendasReq request)
        {
            OtimizaSellerRes<List<DetailsHistoricoVendasRes>> resultado = await _service.GetDetailsByIdAsync(request);

            return Ok(resultado);
        }

        [HttpGet("venda")]
        [Authorize]
        public async Task<ActionResult> GetDetailsAllVendasById([FromQuery] GetDetailsVendaReq request)
        {
            int idUsuarioClaim = int.Parse(User.FindFirstValue("idUsuario")!);
            request.IdUsuario = idUsuarioClaim;

            OtimizaSellerRes<OtimizaSellerPageRes<DetailsVendaRes>> resultado = await _service.GetDetailsAllVendasByIdAsync(request);

            return Ok(resultado);
        }


        [HttpGet("batch")]
        [Authorize]
        public async Task<ActionResult> GetAllBatchsDetails([FromQuery] GetAllBatchsDetailsReq request)
        {
            int idUsuarioClaim = int.Parse(User.FindFirstValue("idUsuario")!);
            request.idUsuario = idUsuarioClaim;

            OtimizaSellerRes<OtimizaSellerPageRes<DetailsHistoricoVendasLoteRes>> resultado = await _service.GetAllBatchsDetailsAsync(request);

            return Ok(resultado);
        }

        /*
        Este método será melhorado ao decorrer do projeto. Pois, assim
        como o método Register, o método foi desenvolvido de forma miníma,
        visto que, para estar completo, depende da conclusão de outros módulos.
        */
        [HttpDelete("{idVendaLote}")]
        [Authorize]
        public async Task<ActionResult> Remove(int idVendaLote)
        {
            OtimizaSellerRes<int> resultado = await _service.RemoveAsync(idVendaLote);

            return Ok(resultado);

        }
    }
}
