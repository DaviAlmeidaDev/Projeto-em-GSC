namespace OtimizaSeller.API.Application.DTOs.Requests
{
    public class UpdateVendaReq
    {
        public DateOnly DataVenda { get; set; }
        public int QuantidadeVendida { get; set; }
        public decimal CustoUnitario { get; set; }
    }
}
