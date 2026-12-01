using AutoMapper;
using InvoiceManagement.Application.Commands;
using InvoiceManagement.Application.Exceptions;
using InvoiceManagement.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace InvoiceManagement.Application.Handlers
{
    public class RemoveInvoiceLineCommandHandler : IRequestHandler<RemoveInvoiceLineCommand, bool>
    {
        private readonly IInvoiceRepository _invoiceRepository;
        private readonly IMapper _mapper;

        public RemoveInvoiceLineCommandHandler(IInvoiceRepository invoiceRepository, IMapper mapper)
        {
            _invoiceRepository = invoiceRepository;
            _mapper = mapper;
        }

        public async Task<bool> Handle(RemoveInvoiceLineCommand request, CancellationToken cancellationToken)
        {
            var invoice = await _invoiceRepository.GetByIdAsync(request.InvoiceId, cancellationToken);
            if (invoice == null)
            {
                throw new ExceptionApplication($"Invoice with Id {request.InvoiceId} not found.");
            }
            var invoiceLine = invoice.InvoiceLines.FirstOrDefault(x => x.Id == request.Id);
            if (invoiceLine == null)
            {
                throw new ExceptionApplication($"Invoice line with Id {request.Id} not found.");
            }
            invoice.RemoveInvoiceLine(invoiceLine);
            await _invoiceRepository.UpdateAsync(invoice, cancellationToken);
            return true;
        }

    }
}
