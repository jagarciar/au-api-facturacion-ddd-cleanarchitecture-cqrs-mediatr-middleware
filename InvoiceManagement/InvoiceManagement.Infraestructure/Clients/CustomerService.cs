using InvoiceManagement.Application.DTOs;
using InvoiceManagement.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace InvoiceManagement.Infraestructure.Clients
{
    public class CustomerService : ICustomerService
    {
        public Task<CustomerInfo?> GetByIdAsync(Guid customerId, CancellationToken cancellationToken)
        {
            return Task.FromResult<CustomerInfo?>(new CustomerInfo
            {
                Name = "John Doe",
                TaxIdentificationNumber = "123456789"
            });
        }
    }
}
