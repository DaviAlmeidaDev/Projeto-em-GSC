using OtimizaSeller.API.Domain.Entities;

namespace OtimizaSeller.API.Authentication.Interfaces
{
    public interface IOtimizaSellerAuthentication
    {
        public void CriptSenha(string senha, out byte[] senhaHash, out byte[] senhaSalt);
        public bool CheckSenha(string senha, byte[] senhaHash, byte[] senhaSalt);
        public string GenerateToken(Usuario usuario);
    }
}
