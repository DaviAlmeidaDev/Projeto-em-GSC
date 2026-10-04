namespace OtimizaSeller.API.Application.DTOs.Responses
{
    public class DetailsHistoricoVendaRes
    {
        public int IdVenda { get; set; }
        public int IdProduto { get; set; }
        public DateTime DataVenda { get; set; }
        public int QuantidadeVendida { get; set; }
        public decimal CustoUnitario { get; set; }
    }
}
