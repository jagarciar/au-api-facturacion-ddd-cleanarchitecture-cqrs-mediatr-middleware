using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace InvoiceManagement.Infraestructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            services.AddDbContext<Persistence.InvoiceDbContext>(options =>
                options.UseInMemoryDatabase("InvoiceDb"));
            services.AddScoped<Application.Interfaces.IInvoiceRepository, Persistence.InvoiceRepository>();
            services.AddScoped<Application.Interfaces.ICustomerService, Clients.CustomerService>();
            return services;
        }
    }
}
