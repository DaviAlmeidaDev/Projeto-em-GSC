using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OtimizaSeller.API.Domain.Entities
{
    [Table("t_usuarios")]
    public class Usuario
    {
        [Key]
        [Column("id_usuario")]
        public int IdUsuario { get; set; }
        [Column("nm_usuario")]
        public required string NomeUsuario { get; set; }
        [Column("nm_email")]
        public required string Email { get; set; }
        [Column("bin_senha_hash")]
        public required byte[] SenhaHash { get; set; }
        [Column("bin_senha_salt")]
        public required byte[] SenhaSalt { get; set; }
        [Column("id_cliente")]
        public required int IdCliente { get; set; }
        [Column("fl_ativo")]
        public required bool Ativo { get; set; }
        [Column("dt_criacao")]
        public DateOnly DataCriacao { get; set; }
        [Column("dt_ult_alteracao")]
        public DateTime DataUltimaAlteracao { get; set; }
    }
}
