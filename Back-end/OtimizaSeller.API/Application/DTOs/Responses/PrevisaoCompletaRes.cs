namespace OtimizaSeller.API.Application.DTOs.Responses
{
    public class PrevisaoCompletaRes
    {
        public List<PrevisaoByProdutoReq> DadosNormais { get; set; } = new();
        public List<PrevisaoByProdutoReq> RegressaoLinear { get; set; } = new();
    }
}
