using AutoMapper;
using InvoiceManagement.Application.Interfaces;
using InvoiceManagement.Application.Queries;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace InvoiceManagement.Application.Handlers
{
    public class GetInvoicesByCustomerQueryHandler : IRequestHandler<GetInvoicesByCustomerQuery, List<DTOs.InvoiceResponse>>
    {
        private readonly IInvoiceRepository _invoiceRepository;
        private readonly IMapper _mapper;

        public GetInvoicesByCustomerQueryHandler(IInvoiceRepository invoiceRepository, IMapper mapper)
        {
            _invoiceRepository = invoiceRepository;
            _mapper = mapper;
        }

        public async Task<List<DTOs.InvoiceResponse>> Handle(GetInvoicesByCustomerQuery request, CancellationToken cancellationToken)
        {
            var invoices = await _invoiceRepository.GetByCustomerIdAsync(request.CustomerId, cancellationToken);
            return _mapper.Map<List<DTOs.InvoiceResponse>>(invoices);
        }
    }
}
