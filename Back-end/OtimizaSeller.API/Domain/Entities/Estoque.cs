using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OtimizaSeller.API.Domain.Entities
{
    [Table("t_estoque")]
    public class Estoque
    {
        [Key]
        [Column("id_estoque")]
        public int IdEstoque { get; set; }
        [Column("id_cliente")]
        public required int IdCliente { get; set; }
        [Column("dt_criacao")]
        public required DateOnly DataCriacao { get; set; }


        [ForeignKey(nameof(IdCliente))]
        public Cliente Cliente { get; set; } = null!;

        public ICollection<EstoqueProdutos> EstoqueProdutos { get; set; } = new List<EstoqueProdutos>();
    }

}
