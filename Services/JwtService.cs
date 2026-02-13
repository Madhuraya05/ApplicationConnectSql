using ApplicationConnectSql.Models;
using ApplicationConnectSql.Services.Interfaces;
using Microsoft.IdentityModel.Tokens;
using Org.BouncyCastle.Crypto;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ApplicationConnectSql.Services
{
    public class JwtService : IJwtService
    {
        private readonly IConfiguration config;
        private readonly EncryptionService encryption;

        public JwtService(IConfiguration config,EncryptionService encryption)
        {
            this.config = config;
            this.encryption = encryption;
        }

        public string GenerateToken(User user)
        {
            var encryptedEmail= encryption.Encrypt(user.Email);
            //Claims are pieces of information about the user stored inside the token
            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Email, encryptedEmail),
                new Claim(ClaimTypes.Role, user.Role)
            };

            //This is the secret key used to sign the token.
            //Server signs token using this key
            //Server verifies token using the same key

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(config["Jwt:Key"]!));

            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: config["Jwt:Issuer"],
                audience: config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
