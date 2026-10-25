namespace OtimizaSeller.API.Application.Services
{
    public class GetDetailsProdutoReq
    {
        public required int IdEstoque { get; set; }
        public required int IdProduto { get; set; }
    }
}
