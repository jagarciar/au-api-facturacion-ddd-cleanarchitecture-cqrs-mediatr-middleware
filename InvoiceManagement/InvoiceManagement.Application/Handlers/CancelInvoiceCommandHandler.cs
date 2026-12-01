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
    public class CancelInvoiceCommandHandler : IRequestHandler<CancelInvoiceCommand, bool>
    {
        private readonly IInvoiceRepository _invoiceRepository;
        private readonly IMapper _mapper;

        public CancelInvoiceCommandHandler(IInvoiceRepository invoiceRepository, IMapper mapper)
        {
            _invoiceRepository = invoiceRepository;
            _mapper = mapper;
        }

        public async Task<bool> Handle(CancelInvoiceCommand command, CancellationToken cancellationToken)
        {
            var invoice = await _invoiceRepository.GetByIdAsync(command.Id, cancellationToken);
            if (invoice == null)
            {
                throw new ExceptionApplication($"Invoice with Id {command.Id} not found.");
            }
            invoice.Cancel();
            await _invoiceRepository.UpdateAsync(invoice, cancellationToken);
            return true;
        }
    }
}
