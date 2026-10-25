namespace OtimizaSeller.API.Application.DTOs.Responses
{
    public class DetailsEstoqueRes
    {
        public required int IdEstoque { get; set; }
        public required string NomeProduto { get; set; }
        public required int QuantidadeAtual { get; set; }
        public required int QuantidadeMinima { get; set; }
        public required int QuantidadeMaxima { get; set; }
        public required decimal CustoUnitario { get; set; }
    }
}
