using OtimizaSeller.API.Domain.Entities;

namespace OtimizaSeller.API.Application.DTOs.Requests
{
    public class RegisterVendaReq
    {
        public int IdProduto { get; set; }
        public int IdEstoque { get; set; }
        public DateOnly DataVenda { get; set; }
        public int QuantidadeVendida { get; set; }
        public decimal CustoUnitario { get; set; }
        public Produto Produto { get; set; } = null!;
    }
}
