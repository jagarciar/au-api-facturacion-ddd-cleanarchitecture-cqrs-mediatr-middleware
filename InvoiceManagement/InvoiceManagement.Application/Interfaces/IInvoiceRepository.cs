using InvoiceManagement.Domain.Entities;
using InvoiceManagement.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace InvoiceManagement.Application.Interfaces
{
    public interface IInvoiceRepository
    {
        Task<Invoice?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
        Task<List<Invoice>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken);
        Task<List<Invoice>> GetByStatusAsync(InvoiceStatus status, CancellationToken cancellationToken);
        Task<Invoice> AddAsync(Invoice invoice, CancellationToken cancellationToken);
        Task<Invoice> UpdateAsync(Invoice invoice, CancellationToken cancellationToken); 
        Task<bool> DeleteAsync(Invoice invoice, CancellationToken cancellationToken);
        Task<List<Invoice>> GetAllAsync(CancellationToken cancellationToken);
    }
}
