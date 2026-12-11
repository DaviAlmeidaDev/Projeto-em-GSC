namespace OtimizaSeller.API.Application.DTOs.Requests
{
    public class RegisterHistoricoVendasReq
    {
        public required IFormFile Arquivo { get; set; }
        public int IdUsuario { get; set; }
    }
}
