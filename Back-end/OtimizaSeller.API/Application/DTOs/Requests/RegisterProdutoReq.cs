using OtimizaSeller.API.Domain.Entities;

namespace OtimizaSeller.API.Application.DTOs.Requests
{
    public class RegisterProdutoReq
    {
        public int IdUsuario { get; set; }
        //public int IdEstoque { get; set; }
        public int QuantidadeAtual { get; set; }
        public int QuantidadeMinima { get; set; }
        public int QuantidadeMaxima { get; set; }
        public decimal CustoUnitario { get; set; }
    }
}
