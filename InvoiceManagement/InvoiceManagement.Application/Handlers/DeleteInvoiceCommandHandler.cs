using InvoiceManagement.Application.Commands;
using InvoiceManagement.Application.Exceptions;
using InvoiceManagement.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace InvoiceManagement.Application.Handlers
{
    public class DeleteInvoiceCommandHandler : IRequestHandler<DeleteInvoiceCommand, bool>
    {
        private readonly IInvoiceRepository _invoiceRepository;

        public DeleteInvoiceCommandHandler(IInvoiceRepository invoiceRepository)
        {
            _invoiceRepository = invoiceRepository;
        }   

        public async Task<bool> Handle(DeleteInvoiceCommand request, CancellationToken cancellationToken)
        {
            var invoice = await _invoiceRepository.GetByIdAsync(request.Id, cancellationToken);
            if (invoice == null)
            {
                throw new ExceptionApplication($"Invoice with ID {request.Id} not found.");
            }
            await _invoiceRepository.DeleteAsync(invoice, cancellationToken);
            return true;
        }
    }
}
