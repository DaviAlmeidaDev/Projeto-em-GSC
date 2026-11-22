using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OtimizaSeller.API.Application.DTOs.Requests;
using OtimizaSeller.API.Application.DTOs.Res;
using OtimizaSeller.API.Application.DTOs.Responses;
using OtimizaSeller.API.Application.Services;

namespace OtimizaSeller.API.Controllers
{
    [Route("api/usuario")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private readonly UsuarioService _service;

        public UsuarioController(UsuarioService service) => _service = service;

        
        [HttpPost("cliente")]
        public async Task<ActionResult> Register(RegisterUsuarioReq request)
        {
            OtimizaSellerRes<DetailsUsuarioRes> resultado = await _service.RegisterClienteAsync(request);

            return Ok(resultado);
        }


        
        [HttpGet("{idUsuario}")]
        [Authorize]
        public async Task<ActionResult> GetDetailsUsuario(int idUsuario)
        {
            OtimizaSellerRes<DetailsUsuarioRes> resultado = await _service.GetDetailsUsuarioAsync(idUsuario);

            return Ok(resultado);
        }


        [HttpPut]
        [Authorize]
        public async Task<ActionResult> UpdateUsuario(UpdateUsuarioReq request)
        {
            OtimizaSellerRes<DetailsUsuarioRes> resultado = await _service.UpdateUsuarioAsync(request);

            return Ok(resultado);
        }

        [HttpDelete("{idUsuario}")]
        [Authorize]
        public async Task RemoveAsync(int idUsuario)
        {
            await _service.RemoveAsync(idUsuario);

            //return Ok(resultado);
        }
    }
}
