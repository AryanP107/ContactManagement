using FluentValidation;
using ContactManager.Application.Interfaces.Services;
using ContactManager.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ContactManager.Application.DependencyInjection
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplication(
            this IServiceCollection services)
        {
            services.AddScoped<IAuthService, AuthService>();

            services.AddValidatorsFromAssembly(typeof(ServiceCollectionExtensions).Assembly, ServiceLifetime.Scoped);

            services.AddScoped<IContactService, ContactService>();
            services.AddScoped<IGroupService, GroupService>();


            return services;
        }
    }
}
