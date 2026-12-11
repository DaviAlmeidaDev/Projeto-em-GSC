using System.ComponentModel.DataAnnotations.Schema;

namespace OtimizaSeller.API.Application.DTOs.Responses
{
    public class DetailsHistoricoVendasLoteRes
    {
        public int IdVendaLote { get; set; }
        public required DateOnly DataCriacao { get; set; }
    }
}
