using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OtimizaSeller.API.Domain.Entities
{
    [Table("t_historico_vendas_lote")]
    public class HistoricoVendasLote
    {
        [Key]
        [Column("id_venda_lote")]
        public int IdVendaLote { get; set; }
        [Column("id_cliente")]
        public required int IdCliente { get; set; }
        [Column("dt_criacao")]
        public required DateOnly DataCriacao { get; set; }
    }
}
