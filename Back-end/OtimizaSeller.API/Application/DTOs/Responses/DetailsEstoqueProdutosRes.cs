namespace OtimizaSeller.API.Application.DTOs.Responses
{
    public class DetailsEstoqueProdutosRes
    {
        public required int IdEstoqueProdutos { get; set; }
        public required int IdEstoque { get; set; }
        public required int IdProduto { get; set; }
        public required int QuantidadeAtual { get; set; }
        public required int QuantidadeMinima { get; set; }
        public required int QuantidadeMaxima { get; set; }
        public required decimal CustoUnitario { get; set; }
    }
}
