using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OtimizaSeller.API.Domain.Entities
{
    [Table("t_estoque_produtos")]
    public class EstoqueProdutos
    {
        [Key]
        [Column("id_estoque_produtos")]
        public required int IdEstoqueProdutos { get; set; }
        [Column("id_estoque")]
        public required int IdEstoque { get; set; }
        [Column("id_produto")]
        public int IdProduto { get; set; }
        [Column("qt_atual")]
        public int QuantidadeAtual { get; set; }
        [Column("qt_minima")]
        public int QuantidadeMinima { get; set; }
        [Column("qt_maxima")]
        public int QuantidadeMaxima { get; set; }
        [Column("vl_custo_unitario")]
        public decimal CustoUnitario { get; set; }
        [Column("dt_criacao")]
        public DateOnly DataCriacao { get; set; }
        [Column("dt_ult_atualizacao")]
        public DateTime DataUltimaAtualizacao { get; set; }

        [ForeignKey(nameof(IdEstoque))]
        public Estoque Estoque { get; set; } = null!;

        [ForeignKey(nameof(IdProduto))]
        public Produto Produto { get; set; } = null!;
    }

}
