namespace OtimizaSeller.API.Application.DTOs.Requests
{
    public class LoginUsuarioReq
    {
        public required string Email { get; set; }
        public required string Senha { get; set; }
    }
}
