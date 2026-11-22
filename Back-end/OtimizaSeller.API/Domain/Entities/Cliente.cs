using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OtimizaSeller.API.Domain.Entities
{
    [Table("t_cliente")]
    public class Cliente
    {
        [Key]
        [Column("id_cliente")]
        public int IdCliente { get; set; }

        [Column("nm_cliente")]
        public required string NomeCliente { get; set; }

        [Column("fl_ativo")]
        public required bool Ativo { get; set; }

        [Column("dt_criacao")]
        public DateOnly DataCriacao { get; set; }

        [Column("dt_ult_alteracao")]
        public DateTime? DataUltimaAlteracao { get; set; }
    }
}
