namespace OtimizaSeller.API.Application.DTOs.Responses
{
    public class PrevisaoByProdutoReq
    {
        public required DateOnly DataVenda{ get; set; }
        public required int NumeroVenda { get; set; }

    }
}
