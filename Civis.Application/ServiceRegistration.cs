using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace Civis.Application
{
    public static class ServiceRegistration
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(ServiceRegistration).Assembly));

            services.AddAutoMapper(Assembly.GetExecutingAssembly());

            return services;
        }
    }
}
