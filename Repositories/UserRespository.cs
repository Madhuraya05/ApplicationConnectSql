
using ApplicationConnectSql.DTOs;
using ApplicationConnectSql.Models;
using ApplicationConnectSql.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ApplicationConnectSql.Repositories
{
    public class UserRespository : IUserRepository
    {
        private readonly SchoolDbContext context;

        public UserRespository(SchoolDbContext context)
        {
            this.context = context;
        }
        public User AddUser(User user)
        {
            context.Users.Add(user);
            return user;
        }

        public async Task<bool> CheckUser(RegisterRequestDto registerRequestDto)
        {
            return await context.Users.AnyAsync(x => x.Email == registerRequestDto.Email);
        }
    }
}
