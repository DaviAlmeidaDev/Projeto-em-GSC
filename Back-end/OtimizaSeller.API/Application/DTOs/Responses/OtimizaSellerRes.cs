namespace OtimizaSeller.API.Application.DTOs.Res
{
    public class OtimizaSellerRes<T>
    {
        public T? Dados {  get; set; }
        public required string Menssagem { get; set; }
        public required bool Status { get; set; }

        public static OtimizaSellerRes<T> Sucesso(T dados, string menssagem)
            => new()
            {
                Dados = dados,
                Menssagem = menssagem,
                Status = true
            };

        public static OtimizaSellerRes<T> Falha(string menssagem)
        => new()
        {
            Dados = default,
            Menssagem = menssagem,
            Status = false
        };
    }
}
