using Microsoft.IdentityModel.Tokens;
using OtimizaSeller.API.Authentication.Interfaces;
using OtimizaSeller.API.Domain.Entities;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace OtimizaSeller.API.Authentication
{
    public class OtimizaSellerAuthentication : IOtimizaSellerAuthentication
    {
        private readonly IConfiguration _config;

        public OtimizaSellerAuthentication(IConfiguration config) => _config = config;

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

        public string GenerateToken(Usuario usuario)
        {
            List<Claim> claims = new()
            {
                new Claim("idUsuario", usuario.IdUsuario.ToString())
            };

            SymmetricSecurityKey key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["JwtSettings:Key"]!));
            SigningCredentials cred = new SigningCredentials(key, SecurityAlgorithms.HmacSha256Signature);

            JwtSecurityToken token = new
            (
                claims: claims,
                signingCredentials: cred,
                expires: DateTime.UtcNow.AddHours(8)
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
