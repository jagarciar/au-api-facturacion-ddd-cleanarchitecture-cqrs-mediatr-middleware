using AutoMapper;
using InvoiceManagement.Application.DTOs;
using InvoiceManagement.Application.Exceptions;
using InvoiceManagement.Application.Interfaces;
using InvoiceManagement.Application.Queries;
using MediatR;

namespace InvoiceManagement.Application.Handlers
{
    public class GetInvoiceByIdQueryHandler : IRequestHandler<GetInvoiceByIdQuery, InvoiceResponse>
    {
        private readonly IInvoiceRepository _invoiceRepository;
        private readonly IMapper _mapper;

        public GetInvoiceByIdQueryHandler(IInvoiceRepository invoiceRepository, IMapper mapper)
        {
            _invoiceRepository = invoiceRepository;
            _mapper = mapper;
        }

        public async Task<InvoiceResponse> Handle(GetInvoiceByIdQuery request, CancellationToken cancellationToken)
        {
            var invoice = await _invoiceRepository.GetByIdAsync(request.Id, cancellationToken);
            if (invoice == null)
            {
                throw new ExceptionApplication($"Invoice with ID {request.Id} not found.");
            }
            return _mapper.Map<InvoiceResponse>(invoice);
        }
    }
}
