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
            OtimizaSellerRes<DetailsProdutoRes> resultado = await _service.RegisterProdutoAsync(request);

            return Ok(resultado);
        }

        //[HttpGet("getprodutodetailsbyids")]
        //public async Task<ActionResult> GetByProdutoIdAsync(GetDetailsProdutoReq request)
        //{
        //    OtimizaSellerRes<DetailsProdutoRes> resultado = await _service.GetProdutoDetailsByIdsAsync(request);

        //    return Ok(resultado);
        //}

        [HttpGet("list")]
        public async Task<ActionResult> List([FromQuery] GetDetailsEstoqueReq request)
        {
            OtimizaSellerRes<OtimizaSellerPageRes<DetailsProdutoRes>> resultado = await _service.ListEstoqueAsync(request);

            return Ok(resultado);
        }

        [HttpPut("update")]
        public async Task<ActionResult> Update(UpdateDetailsProdutoReq request)
        {
            OtimizaSellerRes<DetailsProdutoRes> resultado = await _service.UpdateProdutoDetailsAsync(request);

            return Ok(resultado);
        }

        [HttpDelete("remove/{idProduto}")]
        public async Task<ActionResult> Remove(int idProduto)
        {
            OtimizaSellerRes<int> resultado = await _service.RemoveProdutoAsync(idProduto);

            return Ok(resultado);
        }

    }
}
