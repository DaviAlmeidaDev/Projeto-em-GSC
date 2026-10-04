namespace OtimizaSeller.API.Application.DTOs.Requests
{
    public class RegisterHistoricoVendaReq
    {
        public required IFormFile Planilha { get; set; }
        public required int IdUsuario { get; set; }
    }
}
