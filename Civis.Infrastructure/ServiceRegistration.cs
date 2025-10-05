using Civis.Domain.Interfaces;
using Civis.Infrastructure.Interfaces;
using Civis.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;


namespace Civis.Infrastructure
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddMySqlInfrastructure(this IServiceCollection services, string connectionString)
        {
            services.AddSingleton<IMySqlConnectionFactory>(_ => new MySqlConnectionFactory(connectionString));
            services.AddScoped<IUsuarioRepository, UsuarioRepository>();
            return services;
        }
    }
}
