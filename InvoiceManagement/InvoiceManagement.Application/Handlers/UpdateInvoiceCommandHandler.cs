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
    public class UpdateInvoiceCommandHandler : IRequestHandler<UpdateInvoiceCommand, InvoiceResponse>
    {
        private readonly IInvoiceRepository _invoiceRepository;
        private readonly ICustomerService _customerService;
        private readonly IMapper _mapper;

        public UpdateInvoiceCommandHandler(IInvoiceRepository invoiceRepository, ICustomerService customerService, IMapper mapper)
        {
            _invoiceRepository = invoiceRepository;
            _customerService = customerService;
            _mapper = mapper;
        }

        public async Task<InvoiceResponse> Handle(UpdateInvoiceCommand request, CancellationToken cancellationToken)
        {
            var invoice = await _invoiceRepository.GetByIdAsync(request.Id, cancellationToken);
            if (invoice == null)
            {
                throw new ExceptionApplication($"Invoice with Id {request.Id} not found.");
            }

            var customerInfo = await _customerService.GetByIdAsync(request.CustomerId, cancellationToken);
            if (customerInfo is null)
            {
                throw new ExceptionApplication("Customer not found.");
            }

            var invoiceCustomer = new InvoiceCustomer(
                customerInfo.Name,
                customerInfo.TaxIdentificationNumber);

            invoice.Update(invoiceCustomer,request.CustomerId, request.IssueDate, request.DueDate, _mapper.Map<List<InvoiceLine>>(request.InvoiceLines));
            await _invoiceRepository.UpdateAsync(invoice, cancellationToken);
            return _mapper.Map<InvoiceResponse>(invoice);
        } 
    }
}
