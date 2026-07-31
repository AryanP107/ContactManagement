using ContactManager.Application.Interfaces;
using ContactManager.Application.Interfaces.Infrastructure;
using ContactManager.Application.Interfaces.Repositories;
using ContactManager.Application.Interfaces.Services;
using ContactManager.Infrastructure.Data;
using ContactManager.Infrastructure.Repositories;
using ContactManager.Infrastructure.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
//using Microsoft.Extensions.Options.ConfigurationExtensions;
using Microsoft.Extensions.DependencyInjection;

namespace ContactManager.Infrastructure.DependencyInjection
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection")));

            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IContactRepository, ContactRepository>();
            services.AddScoped<IGroupRepository, GroupRepository>();
            services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            services.Configure<JwtSettings>(
                configuration.GetSection(JwtSettings.SectionName));

            services.AddScoped<IPasswordHasher, PasswordHasher>();
            services.AddScoped<IJwtService, JwtService>();

            services.AddHttpContextAccessor();
            services.AddScoped<ICurrentUserService, CurrentUserService>();
            
            services.AddScoped<IContactGroupRepository, ContactGroupRepository>();

            return services;
        }
    }
}
