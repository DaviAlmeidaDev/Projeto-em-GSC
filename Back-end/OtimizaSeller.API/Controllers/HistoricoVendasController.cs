using Microsoft.AspNetCore.Mvc;
using OtimizaSeller.API.Application.DTOs.Requests;
using OtimizaSeller.API.Application.DTOs.Res;
using OtimizaSeller.API.Application.DTOs.Responses;
using OtimizaSeller.API.Application.Services.Interface;

namespace OtimizaSeller.API.Controllers
{
    [Route("api/historicovendas")]
    [ApiController]
    public class HistoricoVendasController : ControllerBase
    {
        private readonly IHistoricoVendasService _service;

        public HistoricoVendasController(IHistoricoVendasService service) => _service = service;

        [HttpPost("register")]
        public async Task<ActionResult> Register(RegisterHistoricoVendasReq request) 
        {
            OtimizaSellerRes<List<DetailsHistoricoVendasRes>> resultado = await _service.RegisterAsync(request);
            
            return Ok(resultado);
        }

        [HttpGet("getdetailsbyids")]
        public async Task<ActionResult> GetDetailsByIds(GetDetailsHistoricoVendasReq request) 
        {
            OtimizaSellerRes<List<DetailsHistoricoVendasRes>> resultado = await _service.GetDetailsByIdAsync(request);

            return Ok(resultado);
        }

        [HttpGet("getallbatchsdetailsbyid")]
        public async Task<ActionResult> GetAllBatchsDetailsById(int idCliente)
        {
            OtimizaSellerRes<List<DetailsHistoricoVendasLoteRes>> resultado = await _service.GetAllBatchsDetailsByIdAsync(idCliente);

            return Ok(resultado);
        }

        /*
        Este método será melhorado ao decorrer do projeto. Pois, assim
        como o método Register, o método foi desenvolvido de forma miníma,
        visto que para estar completo depende da conclusão de outros módulos.
        */
        [HttpDelete("remove")] 
        public async Task Remove(GetDetailsHistoricoVendasReq request) 
        {
            await _service.RemoveAsync(request);
        }
    }
}
