using Microsoft.AspNetCore.Mvc;
using OtimizaSeller.API.Application.DTOs.Requests;
using OtimizaSeller.API.Application.DTOs.Res;

namespace OtimizaSeller.API.Controllers
{
    [Route("otimizaseller/api/historicovenda")]
    [ApiController]
    public class HistoricoVendaController : ControllerBase
    {
        [HttpPost("Register")]
        public Task<ActionResult> Register(RegisterHistoricoVendaReq historicoVenda) 
        {
            return Ok();
        }

        [HttpPost("GetBy")]
        public Task<ActionResult> Register(RegisterHistoricoVendaReq historicoVenda)
        {
            return Ok();
        }

        [HttpPost("Register")]
        public Task<ActionResult> Register(RegisterHistoricoVendaReq historicoVenda)
        {
            return Ok();
        }

        [HttpPost("Register")]
        public Task<ActionResult> Register(RegisterHistoricoVendaReq historicoVenda)
        {
            return Ok();
        }
    }
}
