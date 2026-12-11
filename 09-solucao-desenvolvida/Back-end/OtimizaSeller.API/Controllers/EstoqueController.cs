using DocumentFormat.OpenXml.Office2016.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OtimizaSeller.API.Application.DTOs.Requests;
using OtimizaSeller.API.Application.DTOs.Res;
using OtimizaSeller.API.Application.DTOs.Responses;
using OtimizaSeller.API.Application.Services.Interface;
using OtimizaSeller.API.Domain.Entities;
using System.Security.Claims;

namespace OtimizaSeller.API.Controllers
{
    [Route("api/estoque")]
    [ApiController]
    public class EstoqueController : ControllerBase
    {
        private readonly IEstoqueService _service;

        public EstoqueController(IEstoqueService service) => _service = service;

        [HttpPost("produto")]
        [Authorize]
        public async Task<ActionResult> Register(RegisterProdutoReq request)
        {
            int idUsuarioClaim = int.Parse(User.FindFirstValue("idUsuario")!);
            request.IdUsuario = idUsuarioClaim;

            OtimizaSellerRes<DetailsProdutoRes> resultado = await _service.RegisterProdutoAsync(request);

            return Ok(resultado);
        }


        [HttpGet("produto/{idProduto}")]
        [Authorize]
        public async Task<ActionResult> GetProdutoDetailsById(int idProduto)
        {
            OtimizaSellerRes<DetailsProdutoRes> resultado = await _service.GetProdutoDetailsByIdAsync(idProduto);

            return Ok(resultado);
        }

        [HttpGet("produto")]
        [Authorize]
        public async Task<ActionResult> GetAllProdutosByEstoque()
        {
            int idUsuarioClaim = int.Parse(User.FindFirstValue("idUsuario")!);

            OtimizaSellerRes<List<Produto>> resultado = await _service.GetAllProdutosByEstoqueAsync(idUsuarioClaim);

            return Ok(resultado);
        }

        [HttpGet("list")]
        [Authorize]
        public async Task<ActionResult> List([FromQuery] GetDetailsEstoqueReq request)
        {
            int idUsuarioClaim = int.Parse(User.FindFirstValue("idUsuario")!);
            request.IdUsuario = idUsuarioClaim;

            OtimizaSellerRes<OtimizaSellerPageRes<DetailsProdutoRes>> resultado = await _service.ListEstoqueAsync(request);

            return Ok(resultado);
        }

        [HttpPut("produto")]
        [Authorize]
        public async Task<ActionResult> Update(DetailsProdutoRes request)
        {
            OtimizaSellerRes<DetailsProdutoRes> resultado = await _service.UpdateProdutoDetailsAsync(request);

            return Ok(resultado);
        }

        [HttpDelete("produto/{idProduto}")]
        [Authorize]
        public async Task<ActionResult> Remove(int idProduto)
        {
            OtimizaSellerRes<int> resultado = await _service.RemoveProdutoAsync(idProduto);

            return Ok(resultado);
        }

    }
}
