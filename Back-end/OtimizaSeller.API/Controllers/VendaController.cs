using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OtimizaSeller.API.Application.DTOs.Requests;
using OtimizaSeller.API.Application.DTOs.Res;
using OtimizaSeller.API.Application.DTOs.Responses;
using OtimizaSeller.API.Application.Services.Interface;

namespace OtimizaSeller.API.Controllers
{
    [Route("api/venda")]
    [ApiController]
    public class VendaController : ControllerBase
    {
        private readonly IVendaService _service;

        public VendaController(IVendaService service) => _service = service;

        [HttpPost]
        [Authorize]
        public async Task<ActionResult> Register(RegisterVendaReq request)
        {
            OtimizaSellerRes<DetailsVendaRes> resultado = await _service.RegisterAsync(request);

            return Ok(resultado);
        }

        [HttpGet("{idVenda}")]
        [Authorize]
        public async Task<ActionResult> GetVendaDetailsById(int idVenda)
        {
            OtimizaSellerRes<DetailsVendaRes?> resultado = await _service.GetByIdAsync(idVenda);

            return Ok(resultado);
        }

        //[HttpGet("list")]
        //[Authorize]
        //public async Task<ActionResult> List([FromQuery] GetDetailsVendaReq request)
        //{
        //    OtimizaSellerRes<OtimizaSellerPageRes<DetailsVendaRes>> resultado = await _service.ListVendaRes(request);

        //    return Ok(resultado);
        //}

        [HttpPut]
        [Authorize]
        public async Task<ActionResult> Update(int id, UpdateVendaReq request)
        {
            OtimizaSellerRes<DetailsVendaRes> resultado = await _service.UpdateAsync(id, request);

            return Ok(resultado);
        }

        //[HttpDelete("{idVenda}")]
        //[Authorize]
        //public async Task<ActionResult> Remove(int idVenda)
        //{
        //    OtimizaSellerRes<int> resultado = await _service.RemoverAsync(idVenda);

        //    return Ok(resultado);
        //}
    }
}
