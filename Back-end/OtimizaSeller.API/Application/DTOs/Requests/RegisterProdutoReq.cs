using OtimizaSeller.API.Domain.Entities;

namespace OtimizaSeller.API.Application.DTOs.Requests
{
    public class RegisterProdutoReq
    {
        public required int IdUsuario { get; set; }
        public required string NomeProduto { get; set; }
        public string? DescricaoProduto { get; set; }
        public required int QuantidadeAtual { get; set; }
        public required int QuantidadeMinima { get; set; }
        public required int QuantidadeMaxima { get; set; }
        public required decimal CustoUnitario { get; set; }
    }
}