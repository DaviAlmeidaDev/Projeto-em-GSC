using OtimizaSeller.API.Domain.Entities;

namespace OtimizaSeller.API.Application.DTOs.Requests
{
    public class EstoqueAtualizarRequest
    {
        public Guid IdEstoque { get; set; }
        public int IdProduto { get; set; }
        public int QuantidadeAtual { get; set; }
        public int QuantidadeMinima { get; set; }
        public int QuantidadeMaxima { get; set; }
        public int CustoUnitario { get; set; }
        public DateTime DataCriacao { get; set; }
        public DateTime DataUltimaAtualizacao { get; set; }
    }
}
