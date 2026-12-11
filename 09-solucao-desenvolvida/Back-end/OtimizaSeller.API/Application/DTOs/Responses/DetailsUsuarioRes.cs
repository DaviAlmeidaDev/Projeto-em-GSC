using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OtimizaSeller.API.Application.DTOs.Responses
{
    public class DetailsUsuarioRes
    {
        public int IdUsuario { get; set; }
        public required string NomeUsuario { get; set; }
        public required string Email { get; set; }
        public required bool Ativo { get; set; }
    }
}
