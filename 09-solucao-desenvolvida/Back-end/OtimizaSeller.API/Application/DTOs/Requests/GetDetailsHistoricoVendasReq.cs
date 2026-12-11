namespace OtimizaSeller.API.Application.DTOs.Requests
{
    public class GetDetailsHistoricoVendasReq
    {
        public required int IdCliente { get; set; }
        public required int IdVendaLote { get; set; }
    }
}
