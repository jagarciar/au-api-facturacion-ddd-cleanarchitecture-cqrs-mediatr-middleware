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
    public class IssueInvoiceCommandHandler : IRequestHandler<IssueInvoiceCommand, bool>
    {
        private readonly IInvoiceRepository _invoiceRepository;
        private readonly IMapper _mapper;

        public IssueInvoiceCommandHandler(IInvoiceRepository invoiceRepository, IMapper mapper)
        {
            _invoiceRepository = invoiceRepository;
            _mapper = mapper;
        }

        public async Task<bool> Handle(IssueInvoiceCommand request, CancellationToken cancellationToken)
        {
            var invoice = await _invoiceRepository.GetByIdAsync(request.Id, cancellationToken);
            if (invoice == null)
            {
                throw new ExceptionApplication($"Invoice with Id {request.Id} not found.");
            }
            invoice.Issue();
            await _invoiceRepository.UpdateAsync(invoice, cancellationToken);
            return true;
        }
    }
}
