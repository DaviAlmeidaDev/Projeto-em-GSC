using DocumentFormat.OpenXml.Office2013.PowerPoint.Roaming;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OtimizaSeller.API.Domain.Entities
{
    [Table("t_venda")]
    public class Venda
    {
        [Key]
        [Column("id_venda")]
        public int IdVenda { get; set; }
        [Column("id_produto")]
        public int IdProduto { get; set; }
        [Column("id_estoque")]
        public int IdEstoque { get; set; }
        [Column("dt_venda")]
        public DateOnly DataVenda { get; set; }
        [Column("qt_vendida")]
        public int QuantidadeVendida { get; set; }
        [Column("vl_custo_unitario")]
        public decimal CustoUnitario { get; set; }

        [ForeignKey(nameof(IdProduto))]
        public Produto Produto { get; set; } = null!;
        [ForeignKey(nameof(IdEstoque))]
        public Estoque Estoque { get; set; } = null!;
    }
}
