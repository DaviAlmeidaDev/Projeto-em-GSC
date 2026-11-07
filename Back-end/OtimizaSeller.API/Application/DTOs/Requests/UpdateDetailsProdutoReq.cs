namespace OtimizaSeller.API.Application.DTOs.Requests
{
    public class UpdateDetailsProdutoReq
    {
        public required int IdProduto { get; set; }
        public required string NomeProduto { get; set; }
        public string? DescricaoProduto { get; set; }
        public required decimal CustoUnitario { get; set; }
        public required int QuantidadeAtual { get; set; }
        public required int QuantidadeMinima { get; set; }
        public required int QuantidadeMaxima { get; set; }
        public required bool Ativo {  get; set; }
    }
}
