namespace OtimizaSeller.API.Application.DTOs.Responses
{
    public class OtimizaSellerResponse<T>
    {
        public T? Dados {  get; set; }
        public required string Menssagem { get; set; }
        public required bool Status { get; set; }

        public static OtimizaSellerResponse<T> Sucesso(T dados, string menssagem)
            => new()
            {
                Dados = dados,
                Menssagem = menssagem,
                Status = true
            };

        public static OtimizaSellerResponse<T> Falha(string menssagem)
        => new()
        {
            Dados = default,
            Menssagem = menssagem,
            Status = false
        };
    }
}
