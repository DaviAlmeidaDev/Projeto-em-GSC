using OtimizaSeller.API.Application.DTOs.Requests;
using OtimizaSeller.API.Application.DTOs.Res;
using OtimizaSeller.API.Application.DTOs.Responses;

namespace OtimizaSeller.API.Application.Services.Interface
{
    public interface IUsuarioService
    {

        public Task<OtimizaSellerRes<string>> LoginAsync(LoginUsuarioReq dto);

        public Task<OtimizaSellerRes<DetailsUsuarioRes>> RegisterClienteAsync(RegisterUsuarioReq dto);

        public Task<OtimizaSellerRes<DetailsUsuarioRes>> GetDetailsUsuarioAsync(int idUsuario);

        public Task<OtimizaSellerRes<DetailsUsuarioRes>> UpdateUsuarioAsync(UpdateUsuarioReq dto);

        public Task RemoveAsync(int idUsuario);
    }
}
