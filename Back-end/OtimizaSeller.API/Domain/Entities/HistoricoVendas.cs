using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OtimizaSeller.API.Domain.Entities
{
    [Table("t_historico_vendas")]
    public class HistoricoVendas
    {
        [Key]
        [Column("id_venda")]
        public int IdVenda { get; set; }
        [Column("id_venda_lote")]
        public int IdVendaLote { get; set; }
        [Column("id_produto")]
        public int IdProduto { get; set; }
        [Column("dt_venda")]
        public DateOnly DataVenda { get; set; }
        [Column("qt_vendida")]
        public int QuantidadeVendida { get; set; }
        [Column("vl_custo_unitario")]
        public decimal CustoUnitario { get; set; }

        [ForeignKey(nameof(IdVendaLote))]
        public HistoricoVendasLote HistoricoVendaLote { get; set; } = null!;

        [ForeignKey(nameof(IdProduto))]
        public Produto Produto { get; set; } = null!;
    }
}
