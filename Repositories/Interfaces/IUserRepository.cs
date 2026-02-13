using ApplicationConnectSql.DTOs;
using ApplicationConnectSql.Models;

namespace ApplicationConnectSql.Repositories.Interfaces
{
    public interface IUserRepository
    {
        User AddUser(User user);

        Task<bool> CheckUser(RegisterRequestDto registerRequestDto);
    }
}
