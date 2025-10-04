using Mentori.Application.Abstractions;
using Mentori.Infrastructure.Repositories;
using Mentori.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Mentori.Infrastructure.DependencyInjection
{
    public static class ServiceCollectionExtensionsRepositories
    {
        public static IServiceCollection AddMentorRepositoriesAndServices(this IServiceCollection services)
        {
            services.AddScoped<IMentorRepository, EfMentorRepository>();
            services.AddScoped<IMentorService, MentorService>();
            return services;
        }
    }
}
