namespace OtimizaSeller.API.Application.DTOs.Responses
{
    public class DetailsVendaRes
    {
        public int IdVenda { get; set; }
        public required int IdProduto { get; set; }
        public required int IdEstoque { get; set; }
        public DateOnly DataVenda { get; set; }
        public int QuantidadeVendida { get; set; }
        public decimal CustoUnitario { get; set; }
        public decimal CustoTotal { get; set; }
    }
}
