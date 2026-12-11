using DocumentFormat.OpenXml.Office2016.Excel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OtimizaSeller.API.Application.DTOs.Requests;
using OtimizaSeller.API.Application.DTOs.Res;
using OtimizaSeller.API.Application.DTOs.Responses;
using OtimizaSeller.API.Application.Services;
using OtimizaSeller.API.Application.Services.Interface;
using System.Security.Claims;

namespace OtimizaSeller.API.Controllers
{
    [Route("api/usuario")]
    [ApiController]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioService _service;

        public UsuarioController(IUsuarioService service) => _service = service;

        
        [HttpPost("cliente")]
        public async Task<ActionResult> Register(RegisterUsuarioReq request)
        {
            OtimizaSellerRes<DetailsUsuarioRes> resultado = await _service.RegisterClienteAsync(request);

            return Ok(resultado);
        }

        [HttpPost("login")]
        public async Task<ActionResult> Login(LoginUsuarioReq request)
        {
            OtimizaSellerRes<string> resultado = await _service.LoginAsync(request);

            return Ok(resultado);
        }

        [Authorize]
        [HttpGet()]
       public async Task<ActionResult> GetDetailsUsuario()
        {
            int idUsuarioClaim = int.Parse(User.FindFirstValue("idUsuario")!);
            OtimizaSellerRes<DetailsUsuarioRes> resultado = await _service.GetDetailsUsuarioAsync(idUsuarioClaim);

            return Ok(resultado);
        }

        [Authorize]
        [HttpPut]
        public async Task<ActionResult> UpdateUsuario(UpdateUsuarioReq request)
        {
            OtimizaSellerRes<DetailsUsuarioRes> resultado = await _service.UpdateUsuarioAsync(request);

            return Ok(resultado);
        }
        
        [Authorize]
        [HttpDelete("{idUsuario}")]
        public async Task RemoveAsync(int idUsuario)
        {
            await _service.RemoveAsync(idUsuario);

            //return Ok(resultado);
        }
    }
}
