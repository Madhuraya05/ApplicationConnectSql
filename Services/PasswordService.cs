using ApplicationConnectSql.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace ApplicationConnectSql.Services
{
    public class PasswordService : IPasswordService
    {

        private readonly PasswordHasher<string> hasher = new();
        public string Hash(string password)
        {
            return hasher.HashPassword(null!, password);
        }

        public bool Verify(string password, string hash)
        {
            return hasher.VerifyHashedPassword(null!, hash, password) == PasswordVerificationResult.Success;
        }
    }
}
