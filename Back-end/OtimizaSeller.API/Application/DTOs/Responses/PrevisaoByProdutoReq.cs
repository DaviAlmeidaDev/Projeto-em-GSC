namespace OtimizaSeller.API.Application.DTOs.Responses
{
    public class PrevisaoByProdutoReq
    {
        public int IdTemp { get; set; }
        public  DateOnly? DataVenda{ get; set; }
        public required int NumeroVenda { get; set; }

    }
}
