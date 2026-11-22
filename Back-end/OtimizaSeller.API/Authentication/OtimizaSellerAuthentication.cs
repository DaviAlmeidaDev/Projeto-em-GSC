using System.Security.Cryptography;
using System.Text;

namespace OtimizaSeller.API.Authentication
{
    public class OtimizaSellerAuthentication
    {
        public void CriptSenha(string senha, out byte[] senhaHash, out byte[] senhaSalt) 
        {
            HMACSHA512 hmac = new();

            senhaHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(senha));
            senhaSalt = hmac.Key;
        }
    
        public bool CheckSenha(string senha, byte[] senhaHash, byte[] senhaSalt) 
        {
            using HMACSHA512 hmac = new(senhaSalt);

            byte[] computeHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(senha));

            return senhaHash.SequenceEqual(computeHash);
        }
    }
}
