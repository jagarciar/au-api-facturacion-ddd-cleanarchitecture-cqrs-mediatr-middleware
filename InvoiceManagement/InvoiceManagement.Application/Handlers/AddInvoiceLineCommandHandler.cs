using AutoMapper;
using InvoiceManagement.Application.Commands;
using InvoiceManagement.Application.DTOs;
using InvoiceManagement.Application.Exceptions;
using InvoiceManagement.Application.Interfaces;
using MediatR;

namespace InvoiceManagement.Application.Handlers
{
    public class AddInvoiceLineCommandHandler : IRequestHandler<AddInvoiceLineCommand, InvoiceLineResponse>
    {
        private readonly IInvoiceRepository _invoiceRepository;
        private readonly IMapper _mapper;

        public AddInvoiceLineCommandHandler(IInvoiceRepository invoiceRepository, IMapper mapper)
        {
            _invoiceRepository = invoiceRepository;
            _mapper = mapper;
        }

        public async Task<InvoiceLineResponse> Handle(AddInvoiceLineCommand command, CancellationToken cancellationToken)
        {
            var invoice = await _invoiceRepository.GetByIdAsync(command.InvoiceId, cancellationToken);
            if (invoice == null)
            {
                throw new ExceptionApplication($"Invoice with ID {command.InvoiceId} not found.");
            }
            var invoiceLine = _mapper.Map<Domain.Entities.InvoiceLine>(command);
            invoice.AddInvoiceLine(invoiceLine);
            await _invoiceRepository.UpdateAsync(invoice, cancellationToken);
            return _mapper.Map<InvoiceLineResponse>(invoiceLine);
        }
    }
}
