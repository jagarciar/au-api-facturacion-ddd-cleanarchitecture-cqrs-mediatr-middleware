using InvoiceManagement.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace InvoiceManagement.Application.Interfaces
{
    public interface IInvoiceRepository
    {
        Task<Invoice> GetByIdAsync(Guid id);
        Task<List<Invoice>> GetByCustomerIdAsync(Guid customerId);
        Task<Invoice> AddAsync(Invoice invoice);
        Task<Invoice> UpdateAsync(Invoice invoice); 
        Task<bool> DeleteAsync(Guid id);
        Task<List<Invoice>> GetAllAsync();
    }
}
