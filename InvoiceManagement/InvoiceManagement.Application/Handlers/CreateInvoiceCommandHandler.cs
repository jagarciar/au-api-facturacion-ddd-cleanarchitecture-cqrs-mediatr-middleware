using AutoMapper;
using InvoiceManagement.Application.Commands;
using InvoiceManagement.Application.DTOs;
using InvoiceManagement.Application.Interfaces;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace InvoiceManagement.Application.Handlers
{
    public class CreateInvoiceCommandHandler : IRequestHandler<CreateInvoiceCommand, InvoiceResponse>
    {
        private readonly IInvoiceRepository _invoiceRepository;
        private readonly ICustomerService _customerService;
        private readonly IMapper _mapper;

        public CreateInvoiceCommandHandler(IInvoiceRepository invoiceRepository, ICustomerService customerService, IMapper mapper)
        {
            _invoiceRepository = invoiceRepository;
            _customerService = customerService;
            _mapper = mapper;
        }

        public async Task<InvoiceResponse> Handle(CreateInvoiceCommand command, CancellationToken cancellationToken)
        {
            var invoice = _mapper.Map<Domain.Entities.Invoice>(command);
            await _invoiceRepository.AddAsync(invoice, cancellationToken);
            return _mapper.Map<InvoiceResponse>(invoice);
        }
    }
}
