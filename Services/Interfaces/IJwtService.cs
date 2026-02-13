using ApplicationConnectSql.Models;

namespace ApplicationConnectSql.Services.Interfaces
{
    public interface IJwtService
    {
        string GenerateToken(User user);
    }
}
