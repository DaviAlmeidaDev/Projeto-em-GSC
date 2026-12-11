namespace OtimizaSeller.API.Application.DTOs.Requests
{
    public class GetDetailsProdutoReq
    {
        public required int idUsuario { get; set; }
        public required int IdProduto { get; set; }
    }
}
