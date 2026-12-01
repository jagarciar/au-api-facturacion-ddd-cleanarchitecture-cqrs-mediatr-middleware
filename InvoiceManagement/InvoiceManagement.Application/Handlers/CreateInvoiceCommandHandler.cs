using AutoMapper;
using InvoiceManagement.Application.Commands;
using InvoiceManagement.Application.DTOs;
using InvoiceManagement.Application.Exceptions;
using InvoiceManagement.Application.Interfaces;
using InvoiceManagement.Domain.Entities;
using InvoiceManagement.Domain.ValueObjects;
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
            var customerInfo = await _customerService.GetByIdAsync(command.CustomerId, cancellationToken);
            if (customerInfo is null)
            {
                throw new ExceptionApplication("Customer not found.");
            }

            var invoiceCustomer = new InvoiceCustomer(
                customerInfo.Name,
                customerInfo.TaxIdentificationNumber);

            var invoiceLines = _mapper.Map<List<InvoiceLine>>(
                command.InvoiceLines);
            var invoice = new Invoice(
                                invoiceCustomer,
                                command.CustomerId,
                                command.IssueDate,
                                command.DueDate,
                                invoiceLines);

            await _invoiceRepository.AddAsync(invoice, cancellationToken);

            return _mapper.Map<InvoiceResponse>(invoice);
        }
    }
}
