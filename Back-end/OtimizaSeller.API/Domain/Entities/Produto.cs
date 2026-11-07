using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OtimizaSeller.API.Domain.Entities
{
    [Table("t_produto")]
    public class Produto()
    {
        [Key]
        [Column("id_produto")]
        public int IdProduto { get; set; }
        [Column("id_estoque")]
        public required int IdEstoque { get; set; }
        [Column("nm_produto")]
        public required string NomeProduto { get; set; }
        [Column("ds_produto")]
        public string? DescricaoProduto { get; set; }
        [Column("vl_custo_unitario")]
        public required decimal CustoUnitario { get; set; }
        [Column("qt_atual")]
        public required int QuantidadeAtual { get; set; }
        [Column("qt_minima")]
        public required int QuantidadeMinima { get; set; }
        [Column("qt_maxima")]
        public required int QuantidadeMaxima { get; set; }
        [Column("fl_ativo")]
        public required bool Ativo { get; set; }
        [Column("dt_criacao")]
        public DateOnly DataCriacao { get; set; }
        [Column("dt_ult_alteracao")]
        public DateTime? DataUltimaAlteracao { get; set; }
    }
}
