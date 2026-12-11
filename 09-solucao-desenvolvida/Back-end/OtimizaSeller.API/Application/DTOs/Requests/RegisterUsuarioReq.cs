namespace OtimizaSeller.API.Application.DTOs.Requests
{
    public class RegisterUsuarioReq
    {
        public int IdCliente { get; set; }
        public required string Nome { get; set; }
        public required string Email { get; set; }
        public required string Senha { get; set; }
        public required string ConfirmaSenha { get; set; }
    }
}
