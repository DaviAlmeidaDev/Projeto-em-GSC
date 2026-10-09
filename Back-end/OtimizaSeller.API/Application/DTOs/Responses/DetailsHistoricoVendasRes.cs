namespace OtimizaSeller.API.Application.DTOs.Responses
{
    public class DetailsHistoricoVendasRes
    {
        public required int IdVenda { get; set; }
        public required string NomeProduto { get; set; }
        public required DateTime DataVenda { get; set; }
        public required int QuantidadeVendida { get; set; }
        public required decimal CustoUnitario { get; set; }
    }
}
