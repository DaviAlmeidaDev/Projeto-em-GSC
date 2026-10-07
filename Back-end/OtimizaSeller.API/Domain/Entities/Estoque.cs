using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OtimizaSeller.API.Domain.Entities
{
    [Table("t_estoque")]
    public class Estoque()
    {
        [Key]
        [Column("id_estoque")]
        public required Guid IdEstoque { get; set; }
        [Column("id_produto")]
        public int IdProduto { get; set; }
        [Column("qt_atual")]
        public int QuantidadeAtual { get; set; }
        [Column("qt_minima")]
        public int QuantidadeMinima { get; set; }
        [Column("qt_maxima")]
        public int QuantidadeMaxima { get; set; }
        [Column("vl_custo_unitario")]
        public int CustoUnitario { get; set; }
        [Column("dt_criacao")]
        public DateTime DataCriacao { get; set; }
        [Column("dt_ult_atualizacao")]
        public DateTime DataUltimaAtualizacao { get; set; }
    }

}
