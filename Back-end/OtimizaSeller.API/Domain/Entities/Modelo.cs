using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OtimizaSeller.API.Domain.Entities
{
    [Table("t_modelos")]
    public class Modelo
    {
        [Key]
        [Column("id_modelo")]
        public int IdModelo { get; set; }

        [Column("id_cliente")]
        public required int IdCliente { get; set; }

        [Column("nm_algoritmo")]
        public required string NomeAlgoritmo { get; set; }

        [Column("dt_treinamento")]
        public required DateTime DataTreinamento { get; set; }

        [Column("dt_ult_alteracao")]
        public required DateTime DataUltimaAlteracao { get; set; }

        [Column("dt_criacao")]
        public required DateOnly DataCriacao { get; set; }

    }
}
