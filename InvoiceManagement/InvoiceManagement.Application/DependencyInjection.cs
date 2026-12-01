using InvoiceManagement.Application.Mappings;
using Microsoft.Extensions.DependencyInjection;

namespace InvoiceManagement.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));
            services.AddAutoMapper(cfg => { }, typeof(InvoiceProfile));
            return services;
        }
    }
}
