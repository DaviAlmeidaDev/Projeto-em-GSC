namespace OtimizaSeller.API.Application.DTOs.Requests
{
    public class GetDetailsVendasReq
    {
        public int IdUsuario { get; set;  }
        public required int IdVenda {  get; set; }
    }
}
