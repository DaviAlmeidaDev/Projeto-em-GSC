namespace OtimizaSeller.API.Application.DTOs.Requests
{
    public class UpdateUsuarioReq
    {
        public int IdUsuario { get; set; }
        public required string Nome { get; set; }
        public required string Email { get; set; }
        public required string Senha { get; set; }
        public required string ConfirmaSenha { get; set; }
        public required bool Ativo {  get; set; }
    }
}
