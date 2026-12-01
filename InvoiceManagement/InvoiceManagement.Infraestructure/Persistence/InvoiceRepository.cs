using InvoiceManagement.Application.Interfaces;
using InvoiceManagement.Domain.Entities;
using InvoiceManagement.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace InvoiceManagement.Infraestructure.Persistence
{
    public class InvoiceRepository : IInvoiceRepository
    {
        private readonly InvoiceDbContext _context;

        public InvoiceRepository(InvoiceDbContext context)
        {
            _context = context;
        }

        public async Task<Invoice> AddAsync(Invoice invoice, CancellationToken cancellationToken)
        {
            await _context.Invoices.AddAsync(invoice, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);
            return invoice;
        }

        public async Task<bool> DeleteAsync(Invoice invoice, CancellationToken cancellationToken)
        {
            _context.Invoices.Remove(invoice);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<List<Invoice>> GetAllAsync(CancellationToken cancellationToken)
        {
            return await _context.Invoices.ToListAsync(cancellationToken);
        }

        public async Task<List<Invoice>> GetByCustomerIdAsync(Guid customerId, CancellationToken cancellationToken)
        {
            return await _context.Invoices.Where(i => i.CustomerId == customerId).ToListAsync(cancellationToken);
        }

        public async Task<Invoice?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
        {
            return await _context.Invoices.FirstOrDefaultAsync(i => i.Id == id, cancellationToken);
        }

        public async Task<List<Invoice>> GetByStatusAsync(InvoiceStatus status, CancellationToken cancellationToken)
        {
            return await _context.Invoices.Where(i => i.Status == status).ToListAsync(cancellationToken);
        }

        public async Task<Invoice> UpdateAsync(Invoice invoice, CancellationToken cancellationToken)
        {
            _context.Invoices.Update(invoice);
            await _context.SaveChangesAsync(cancellationToken);
            return invoice;
        }
    }
}
