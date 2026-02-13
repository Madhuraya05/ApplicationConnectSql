using ApplicationConnectSql.Interfaces;
using ApplicationConnectSql.Repositories;
using ApplicationConnectSql.Repositories.Interfaces;
using ApplicationConnectSql.Services;
using ApplicationConnectSql.Services.Interfaces;

namespace ApplicationConnectSql.Configurations
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            services.AddScoped<IStudentRepository, StudentRepository>();

            services.AddScoped<IStudentServicecs, StudentService>();

            services.AddScoped<IPasswordService, PasswordService>();

            services.AddScoped<IUserRepository, UserRespository>();

            services.AddScoped<IJwtService, JwtService>();

            services.AddSingleton<RsaKeyService>();

            services.AddScoped<EncryptionService>();

            services.AddScoped<IUnitOfWork, UnitOfWork>();
            return services;

        }

        public static IServiceCollection AddMappingServices(this IServiceCollection services)
        {
            services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

            return services; 
        }
    }
}
