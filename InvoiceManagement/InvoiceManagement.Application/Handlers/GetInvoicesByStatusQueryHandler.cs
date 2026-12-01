using AutoMapper;
using InvoiceManagement.Application.Interfaces;
using InvoiceManagement.Application.Queries;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace InvoiceManagement.Application.Handlers
{
    public class GetInvoicesByStatusQueryHandler : IRequestHandler<GetInvoicesByStatusQuery, List<DTOs.InvoiceResponse>>
    {
        private readonly IInvoiceRepository _invoiceRepository;
        private readonly IMapper _mapper;

        public GetInvoicesByStatusQueryHandler(IInvoiceRepository invoiceRepository, IMapper mapper)
        {
            _invoiceRepository = invoiceRepository;
            _mapper = mapper;
        }

        public async Task<List<DTOs.InvoiceResponse>> Handle(GetInvoicesByStatusQuery request, CancellationToken cancellationToken)
        {
            var invoices = await _invoiceRepository.GetByStatusAsync(request.Status, cancellationToken);
            return _mapper.Map<List<DTOs.InvoiceResponse>>(invoices);
        }
    }
}
