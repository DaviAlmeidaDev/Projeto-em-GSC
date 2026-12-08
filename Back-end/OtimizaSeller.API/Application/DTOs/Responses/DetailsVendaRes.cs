namespace OtimizaSeller.API.Application.DTOs.Responses
{
    public class DetailsVendaRes
    {
        public required int IdVendaLote { get; set; }
        public required int IdVenda { get; set; }
        public required string NomeProduto { get; set; }
        public DateOnly DataVenda { get; set; }
        public required int QuantidadeVendida { get; set; }
        public required decimal CustoUnitario { get; set; }
        public required decimal CustoTotal { get; set; }
    }
}
