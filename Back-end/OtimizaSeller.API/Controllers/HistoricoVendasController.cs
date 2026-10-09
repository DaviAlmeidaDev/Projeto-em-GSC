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

        [HttpPost("Register")]
        public async Task<ActionResult> Register(RegisterHistoricoVendasReq historicoVenda) 
        {
            OtimizaSellerRes<List<DetailsHistoricoVendasRes>> resultado = await _service.RegisterAsync(historicoVenda);
            
            return Ok(resultado);
        }

        [HttpGet("GetDetailsById/{idCliente}")]
        public async Task<ActionResult> GetDetailsById(int idCliente) 
        {
            OtimizaSellerRes<List<DetailsHistoricoVendasRes>> resultado = await _service.GetDetailsByIdAsync(idCliente);

            return Ok(resultado);
        }

        /*
        Este método será melhorado ao decorrer do projeto. Pois, assim
        como o método Register, o método foi desenvolvido de forma miníma,
        visto que para estar completo depende da conclusão de outros módulos.
        */
        [HttpDelete("Remove/{idCliente}")] 
        public async Task Remove(int idCliente) 
        {
            await _service.RemoveAsync(idCliente);
        }
    }
}
