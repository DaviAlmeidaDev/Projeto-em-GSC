namespace OtimizaSeller.API.Application.DTOs.Requests
{
    public class GetDetailsEstoqueProdutosReq
    {
        public int IdEstoqueProdutos { get; set; }
        public int IdCliente { get; set; }
        public int IdEstoque { get; set; }
    }
}
