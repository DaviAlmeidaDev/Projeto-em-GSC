namespace OtimizaSeller.API.Application.DTOs.Requests
{
    public class GetDetailsVendaReq
    {
        public int IdUsuario { get; set; }
        public required int PageNumber { get; set; }
    }
}
