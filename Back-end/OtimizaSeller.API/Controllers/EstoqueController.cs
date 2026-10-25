using Microsoft.AspNetCore.Mvc;
using OtimizaSeller.API.Application.DTOs.Requests;
using OtimizaSeller.API.Application.DTOs.Res;
using OtimizaSeller.API.Application.DTOs.Responses;
using OtimizaSeller.API.Application.Services.Interface;

namespace OtimizaSeller.API.Controllers
{
    [Route("api/estoque")]
    [ApiController]
    public class EstoqueController : ControllerBase
    {
        private readonly IEstoqueService _service;

        public EstoqueController(IEstoqueService service) => _service = service;

        [HttpPost("register")]
        public async Task<ActionResult> Register(RegisterProdutoReq request)
        {
            OtimizaSellerRes<List<ListEstoqueRes>> resultado = await _service.RegisterProdutoAsync(request);

            return Ok(resultado);
        }

        [HttpGet("listestoque/{idUsuario}")]
        public async Task<ActionResult> ListEstoqueAsync(int idUsuario)
        {
            OtimizaSellerRes<List<ListEstoqueRes>> resultado = await _service.ListEstoqueAsync(idUsuario);

            return Ok(resultado);
        }
    }
}
