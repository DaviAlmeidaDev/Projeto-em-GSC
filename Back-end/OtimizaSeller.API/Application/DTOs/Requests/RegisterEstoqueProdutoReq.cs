using OtimizaSeller.API.Domain.Entities;

namespace OtimizaSeller.API.Application.DTOs.Requests
{
    public class RegisterEstoqueProdutoReq
    {
        public int IdEstoqueProdutos { get; set; }
        public required Estoque Estoque { get; set; }
        public required Produto Produto { get; set; }
        public required Usuario Usuario { get; set; }
        public int IdUsuario { get; set; }
        public int IdEstoque { get; set; }
        public int IdProduto { get; set; }
        public int QuantidadeAtual { get; set; }
        public int QuantidadeMinima { get; set; }
        public int QuantidadeMaxima { get; set; }
        public decimal CustoUnitario { get; set; }
        public DateTime DataUltimaAtualizacao { get; set; }
    }
}
