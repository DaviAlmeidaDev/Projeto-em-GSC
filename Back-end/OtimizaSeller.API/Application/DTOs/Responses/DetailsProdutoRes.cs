using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OtimizaSeller.API.Application.DTOs.Responses
{
    public class DetailsProdutoRes
    {
        public required int IdProduto { get; set; }
        public required string NomeProduto { get; set; }
        public required string? DescricaoProduto { get; set; }
        public required decimal CustoUnitario { get; set; }
        public required int QuantidadeAtual { get; set; }
        public required int QuantidadeMinima { get; set; }
        public required int QuantidadeMaxima { get; set; }
        public required bool Ativo { get; set; }
    }
}
