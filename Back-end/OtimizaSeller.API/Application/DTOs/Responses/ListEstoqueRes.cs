namespace OtimizaSeller.API.Application.DTOs.Responses
{
    public class ListEstoqueRes
    {
        public required int IdEstoque { get; set; }
        public required string NomeProduto { get; set; }
        public required int QuantidadeAtual { get; set; }
        public required int QuantidadeMaxima { get; set; }
    }
}
