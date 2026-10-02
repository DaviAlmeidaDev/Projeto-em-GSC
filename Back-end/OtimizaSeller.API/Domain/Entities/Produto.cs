using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OtimizaSeller.API.Domain.Entities
{
    [Table("t_produtos")]
    public class Produto()
    {
        [Key]
        [Column("id_produto")]
        public int IdProduto { get; set; }
        [Column("id_cliente")]
        public int IdCliente { get; set; }
        [Column("nm_produto")]
        public required string NomeProduto { get; set; }
        [Column("ds_produto")]
        public required string DescricaoProdutoD { get; set; }
        [Column("vl_custo")]
        public decimal Custo { get; set; }
        [Column("fl_ativo")]
        public bool Ativo { get; set; }
        [Column("dt_criacao")]
        public DateOnly DataCriacao { get; set; }
        [Column("dt_ult_alteracao")]
        public DateTime DataUltimaAlteracao { get; set; }
    }

}
