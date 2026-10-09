using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OtimizaSeller.API.Domain.Entities
{
    [Table("t_historicos_vendas")]
    public class HistoricoVendas
    {
        [Key]
        [Column("id_venda")]
        public int IdVenda { get; set; }
        [Column("id_cliente")]
        public int IdCliente { get; set; }
        [Column("id_produto")]
        public int IdProduto { get; set; }
        [Column("dt_venda")]
        public DateOnly DataVenda { get; set; }
        [Column("qt_vendida")]
        public int QuantidadeVendida { get; set; }
        [Column("vl_custo_unitario")]
        public decimal CustoUnitario { get; set; }
        [Column("dt_criacao")]
        public DateOnly DataCriacao { get; set; }
        [Column("dt_ult_alteracao")]
        public DateTime DataUltimaAlteracao { get; set; }

        public Produto Produto { get; set; } = null!;
    }
}
