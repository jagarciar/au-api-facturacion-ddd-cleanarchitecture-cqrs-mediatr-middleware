using InvoiceManagement.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace InvoiceManagement.Application.Interfaces
{
    public interface ICustomerService
    {
        Task<CustomerInfo?> GetByIdAsync(
        Guid customerId,
        CancellationToken cancellationToken);
    }
}
