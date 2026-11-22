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

        
        [HttpPost("cliente/register")]
        public async Task<ActionResult> Register(RegisterUsuarioReq request)
        {
            OtimizaSellerRes<DetailsUsuarioRes> resultado = await _service.RegisterClienteAsync(request);

            return Ok(resultado);
        }
    }
}
